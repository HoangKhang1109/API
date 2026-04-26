using InteractHub.Application.Core.Services;
using InteractHub.Application.Hubs;
using InteractHub.Application.Interfaces;
using InteractHub.Application.Models.DTOs;
using InteractHub.Application.Models.Responses;
using InteractHub.Domain.Core.Repositories;
using InteractHub.Domain.Core.Specifications;
using InteractHub.Domain.Entities;
using InteractHub.Domain.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace InteractHub.Application.Services
{
    public class NotificationService : INotificationService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IHubContext<NotificationHub> _hubContext;
        private readonly ILoggerService _loggerService;

        public NotificationService(
            IUnitOfWork unitOfWork,
            UserManager<ApplicationUser> userManager,
            IHubContext<NotificationHub> hubContext,
            ILoggerService loggerService)
        {
            _unitOfWork = unitOfWork;
            _userManager = userManager;
            _hubContext = hubContext;
            _loggerService = loggerService;
        }

        public async Task SendNotificationAsync(
            Guid recipientId,
            Guid? senderId,
            NotificationType type,
            string message,
            string? url = null)
        {
            if (recipientId == Guid.Empty || string.IsNullOrWhiteSpace(message))
            {
                return;
            }

            var repository = _unitOfWork.Repository<Notification>();
            var entity = new Notification
            {
                Id = Guid.NewGuid(),
                RecipientId = recipientId,
                SenderId = senderId,
                Type = type,
                Message = message.Trim(),
                Url = NormalizeUrl(url),
                IsRead = false,
                CreatedOn = DateTimeOffset.UtcNow
            };

            await repository.AddAsync(entity);
            await _unitOfWork.SaveChangesAsync();

            var dto = await ToDto(entity);
            await _hubContext.Clients.User(recipientId.ToString())
                .SendAsync("notification_received", dto);

            _loggerService.LogInfo($"Notification {entity.Id} sent to user {recipientId}");
        }

        public async Task<bool> MarkAsReadAsync(Guid currentUserId, Guid notificationId)
        {
            var repository = _unitOfWork.Repository<Notification>();
            var entity = await repository.FirstOrDefaultAsync(
                new NotificationByIdAndRecipientSpecification(notificationId, currentUserId));
            if (entity == null)
            {
                return false;
            }

            if (!entity.IsRead)
            {
                entity.IsRead = true;
                repository.Update(entity);
                await _unitOfWork.SaveChangesAsync();
            }

            return true;
        }

        public async Task<int> MarkAllAsReadAsync(Guid currentUserId)
        {
            var repository = _unitOfWork.Repository<Notification>();
            var unread = await repository.ListAsync(new UnreadNotificationsByRecipientSpecification(currentUserId));
            if (unread.Count == 0)
            {
                return 0;
            }

            foreach (var item in unread)
            {
                item.IsRead = true;
                repository.Update(item);
            }

            await _unitOfWork.SaveChangesAsync();
            return unread.Count;
        }

        public async Task<GetNotificationsRes> GetMyNotificationsAsync(Guid currentUserId, int pageNumber, int pageSize)
        {
            pageNumber = pageNumber <= 0 ? 1 : pageNumber;
            pageSize = pageSize <= 0 ? 20 : Math.Min(pageSize, 100);
            var skip = (pageNumber - 1) * pageSize;

            var repository = _unitOfWork.Repository<Notification>();
            var notifications = await repository.ListAsync(
                new NotificationsByRecipientPagedSpecification(currentUserId, skip, pageSize));
            var total = await repository.CountAsync(new NotificationsCountByRecipientSpecification(currentUserId));

            var senderIds = notifications
                .Where(x => x.SenderId.HasValue)
                .Select(x => x.SenderId!.Value)
                .Distinct()
                .ToList();
            var senderMap = await BuildSenderMap(senderIds);

            return new GetNotificationsRes
            {
                Data = notifications.Select(x =>
                {
                    senderMap.TryGetValue(x.SenderId ?? Guid.Empty, out var senderName);
                    return new NotificationDTO
                    {
                        Id = x.Id,
                        RecipientId = x.RecipientId,
                        SenderId = x.SenderId,
                        SenderName = senderName ?? string.Empty,
                        Message = x.Message,
                        Type = x.Type,
                        TypeText = x.Type.ToString(),
                        IsRead = x.IsRead,
                        Url = x.Url,
                        CreatedOn = x.CreatedOn
                    };
                }).ToList(),
                TotalCount = total,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }

        public async Task<GetUnreadNotificationCountRes> GetUnreadCountAsync(Guid currentUserId)
        {
            var repository = _unitOfWork.Repository<Notification>();
            var count = await repository.CountAsync(new UnreadNotificationsByRecipientSpecification(currentUserId));
            return new GetUnreadNotificationCountRes { Count = count };
        }

        private async Task<NotificationDTO> ToDto(Notification entity)
        {
            string senderName = string.Empty;
            if (entity.SenderId.HasValue)
            {
                var sender = await _userManager.Users.FirstOrDefaultAsync(x => x.Id == entity.SenderId.Value);
                if (sender != null)
                {
                    senderName = $"{sender.FirstName} {sender.LastName}".Trim();
                }
            }

            return new NotificationDTO
            {
                Id = entity.Id,
                RecipientId = entity.RecipientId,
                SenderId = entity.SenderId,
                SenderName = senderName,
                Message = entity.Message,
                Type = entity.Type,
                TypeText = entity.Type.ToString(),
                IsRead = entity.IsRead,
                Url = entity.Url,
                CreatedOn = entity.CreatedOn
            };
        }

        private async Task<Dictionary<Guid, string>> BuildSenderMap(IEnumerable<Guid> senderIds)
        {
            var ids = senderIds.Distinct().ToList();
            if (ids.Count == 0)
            {
                return new Dictionary<Guid, string>();
            }

            var users = await _userManager.Users
                .Where(x => ids.Contains(x.Id))
                .ToListAsync();

            return users.ToDictionary(x => x.Id, x => $"{x.FirstName} {x.LastName}".Trim());
        }

        private static string? NormalizeUrl(string? url)
        {
            if (string.IsNullOrWhiteSpace(url))
            {
                return null;
            }

            return url.Trim();
        }
    }
}
