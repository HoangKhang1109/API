using InteractHub.Application.Core.Services;
using InteractHub.Application.Interfaces;
using InteractHub.Application.Models.DTOs;
using InteractHub.Application.Models.Requests;
using InteractHub.Application.Models.Responses;
using InteractHub.Domain.Core.Repositories;
using InteractHub.Domain.Core.Specifications;
using InteractHub.Domain.Entities;
using InteractHub.Domain.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace InteractHub.Application.Services
{
    public class ReportService : IReportService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILoggerService _loggerService;

        public ReportService(
            IUnitOfWork unitOfWork,
            UserManager<ApplicationUser> userManager,
            ILoggerService loggerService)
        {
            _unitOfWork = unitOfWork;
            _userManager = userManager;
            _loggerService = loggerService;
        }

        public async Task<CreatePostReportRes> CreatePostReport(Guid currentUserId, CreatePostReportReq request)
        {
            if (request.PostId == Guid.Empty)
            {
                throw new ArgumentException("PostId không hợp lệ.");
            }

            var reason = request.Reason?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(reason))
            {
                throw new ArgumentException("Lý do report không được để trống.");
            }

            var postRepository = _unitOfWork.Repository<Post>();
            var reportRepository = _unitOfWork.Repository<PostReport>();

            var post = await postRepository.FirstOrDefaultAsync(new PostByIdSpecification(request.PostId));
            if (post == null)
            {
                throw new KeyNotFoundException("Không tìm thấy bài viết.");
            }

            if (post.UserId == currentUserId)
            {
                throw new InvalidOperationException("Không thể report bài viết của chính mình.");
            }

            var existingPending = await reportRepository.FirstOrDefaultAsync(
                new PostReportByReporterAndPostPendingSpecification(currentUserId, request.PostId));
            if (existingPending != null)
            {
                throw new InvalidOperationException("Bạn đã report bài viết này và đang chờ xử lý.");
            }

            var entity = new PostReport
            {
                Id = Guid.NewGuid(),
                ReporterId = currentUserId,
                PostId = request.PostId,
                Reason = reason,
                Description = Normalize(request.Description),
                Status = ReportStatus.Pending,
                CreatedBy = currentUserId
            };

            await reportRepository.AddAsync(entity);
            await _unitOfWork.SaveChangesAsync();

            var userMap = await BuildUserMap(new[] { currentUserId });
            _loggerService.LogInfo($"User {currentUserId} created report {entity.Id} for post {request.PostId}");

            return new CreatePostReportRes
            {
                Message = "Report bài viết thành công.",
                Data = ToDto(entity, userMap)
            };
        }

        public async Task<GetPostReportsRes> GetMyReports(Guid currentUserId)
        {
            var reportRepository = _unitOfWork.Repository<PostReport>();
            var reports = await reportRepository.ListAsync(new PostReportsByReporterSpecification(currentUserId));
            var userIds = reports.SelectMany(x => new[] { x.ReporterId, x.ProcessedBy }).Where(x => x.HasValue).Select(x => x!.Value);
            var userMap = await BuildUserMap(userIds);

            return new GetPostReportsRes
            {
                Data = reports.Select(x => ToDto(x, userMap)).ToList()
            };
        }

        public async Task<GetPostReportsRes> GetPendingReports()
        {
            var reportRepository = _unitOfWork.Repository<PostReport>();
            var reports = await reportRepository.ListAsync(new PostReportsByStatusSpecification(ReportStatus.Pending));
            var userIds = reports.SelectMany(x => new[] { x.ReporterId, x.ProcessedBy }).Where(x => x.HasValue).Select(x => x!.Value);
            var userMap = await BuildUserMap(userIds);

            return new GetPostReportsRes
            {
                Data = reports.Select(x => ToDto(x, userMap)).ToList()
            };
        }

        public async Task<ProcessPostReportRes> ProcessReport(Guid currentUserId, Guid reportId, ProcessPostReportReq request)
        {
            var reportRepository = _unitOfWork.Repository<PostReport>();
            var postRepository = _unitOfWork.Repository<Post>();

            var report = await reportRepository.FirstOrDefaultAsync(new PostReportByIdSpecification(reportId));
            if (report == null)
            {
                throw new KeyNotFoundException("Không tìm thấy report.");
            }

            if (report.Status != ReportStatus.Pending)
            {
                throw new InvalidOperationException("Report này đã được xử lý trước đó.");
            }

            var note = Normalize(request.ResolutionNote);
            report.Status = request.ShouldTakeAction ? ReportStatus.Reviewed : ReportStatus.Rejected;
            report.ResolutionNote = note;
            report.ProcessedBy = currentUserId;
            report.ProcessedOn = DateTimeOffset.UtcNow;
            report.LastModifiedBy = currentUserId;

            if (request.ShouldTakeAction)
            {
                var post = await postRepository.FirstOrDefaultAsync(new PostByIdSpecification(report.PostId));
                if (post != null && !post.IsDeleted)
                {
                    post.IsDeleted = true;
                    post.LastModifiedBy = currentUserId;
                    postRepository.Update(post);
                }
            }

            reportRepository.Update(report);
            await _unitOfWork.SaveChangesAsync();

            var userMap = await BuildUserMap(new[] { report.ReporterId, currentUserId });
            _loggerService.LogInfo($"User {currentUserId} processed report {reportId} with action {request.ShouldTakeAction}");

            return new ProcessPostReportRes
            {
                Message = "Xử lý report thành công.",
                Data = ToDto(report, userMap)
            };
        }

        private async Task<Dictionary<Guid, string>> BuildUserMap(IEnumerable<Guid> userIds)
        {
            var ids = userIds.Distinct().ToList();
            if (ids.Count == 0)
            {
                return new Dictionary<Guid, string>();
            }

            var users = await _userManager.Users
                .Where(x => ids.Contains(x.Id))
                .ToListAsync();

            return users.ToDictionary(x => x.Id, x => $"{x.FirstName} {x.LastName}".Trim());
        }

        private static PostReportDTO ToDto(PostReport entity, IReadOnlyDictionary<Guid, string> userMap)
        {
            userMap.TryGetValue(entity.ReporterId, out var reporterName);

            string? processedByName = null;
            if (entity.ProcessedBy.HasValue && userMap.TryGetValue(entity.ProcessedBy.Value, out var processorName))
            {
                processedByName = processorName;
            }

            return new PostReportDTO
            {
                Id = entity.Id,
                PostId = entity.PostId,
                ReporterId = entity.ReporterId,
                ReporterName = reporterName ?? string.Empty,
                Reason = entity.Reason,
                Description = entity.Description,
                Status = entity.Status,
                StatusText = entity.Status.ToString(),
                ResolutionNote = entity.ResolutionNote,
                ProcessedBy = entity.ProcessedBy,
                ProcessedByName = processedByName,
                ProcessedOn = entity.ProcessedOn,
                CreatedOn = entity.CreatedOn
            };
        }

        private static string? Normalize(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return null;
            }

            return value.Trim();
        }
    }
}
