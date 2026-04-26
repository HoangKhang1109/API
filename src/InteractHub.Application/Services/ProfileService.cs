using InteractHub.Application.Core.Services;
using InteractHub.Application.Interfaces;
using InteractHub.Application.Models.DTOs;
using InteractHub.Application.Models.Requests;
using InteractHub.Application.Models.Responses;
using InteractHub.Domain.Core.Repositories;
using InteractHub.Domain.Core.Specifications;
using InteractHub.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace InteractHub.Application.Services
{
    public class ProfileService : IProfileService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILoggerService _loggerService;

        public ProfileService(
            UserManager<ApplicationUser> userManager,
            IUnitOfWork unitOfWork,
            ILoggerService loggerService)
        {
            _userManager = userManager;
            _unitOfWork = unitOfWork;
            _loggerService = loggerService;
        }

        public async Task<GetProfileRes> GetMyProfile(Guid currentUserId)
        {
            var user = await _userManager.Users.FirstOrDefaultAsync(x => x.Id == currentUserId)
                ?? throw new KeyNotFoundException("Không tìm thấy người dùng.");

            var stats = await BuildStats(user.Id);
            return new GetProfileRes
            {
                Data = ToProfileDto(user, stats)
            };
        }

        public async Task<GetProfileRes?> GetProfileByUserId(Guid userId)
        {
            var user = await _userManager.Users.FirstOrDefaultAsync(x => x.Id == userId);
            if (user == null)
            {
                return null;
            }

            var stats = await BuildStats(user.Id);
            return new GetProfileRes
            {
                Data = ToProfileDto(user, stats)
            };
        }

        public async Task<UpdateMyProfileRes> UpdateMyProfile(Guid currentUserId, UpdateMyProfileReq request)
        {
            var user = await _userManager.Users.FirstOrDefaultAsync(x => x.Id == currentUserId)
                ?? throw new KeyNotFoundException("Không tìm thấy người dùng.");

            var firstName = request.FirstName?.Trim() ?? string.Empty;
            var lastName = request.LastName?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName))
            {
                throw new ArgumentException("Họ và tên không được để trống.");
            }

            user.FirstName = firstName;
            user.LastName = lastName;
            user.PhoneNumber = Normalize(request.PhoneNumber);
            user.AvatarUrl = Normalize(request.AvatarUrl);
            user.Bio = Normalize(request.Bio);
            user.Gender = Normalize(request.Gender);
            user.Address = Normalize(request.Address);
            user.DateOfBirth = request.DateOfBirth;
            user.LastModifiedBy = currentUserId;

            var updateResult = await _userManager.UpdateAsync(user);
            if (!updateResult.Succeeded)
            {
                var errors = string.Join("; ", updateResult.Errors.Select(x => x.Description));
                throw new InvalidOperationException(errors);
            }

            var stats = await BuildStats(user.Id);
            _loggerService.LogInfo($"User {currentUserId} updated profile");

            return new UpdateMyProfileRes
            {
                Message = "Cập nhật thông tin cá nhân thành công.",
                Data = ToProfileDto(user, stats)
            };
        }

        public async Task ChangePassword(Guid currentUserId, ChangePasswordReq request)
        {
            var user = await _userManager.Users.FirstOrDefaultAsync(x => x.Id == currentUserId)
                ?? throw new KeyNotFoundException("Không tìm thấy người dùng.");

            if (string.IsNullOrWhiteSpace(request.CurrentPassword) || string.IsNullOrWhiteSpace(request.NewPassword))
            {
                throw new ArgumentException("Mật khẩu hiện tại và mật khẩu mới không được để trống.");
            }

            var result = await _userManager.ChangePasswordAsync(user, request.CurrentPassword, request.NewPassword);
            if (!result.Succeeded)
            {
                var errors = string.Join("; ", result.Errors.Select(x => x.Description));
                throw new InvalidOperationException(errors);
            }

            _loggerService.LogInfo($"User {currentUserId} changed password");
        }

        private async Task<ProfileStatsDTO> BuildStats(Guid userId)
        {
            var postRepository = _unitOfWork.Repository<Post>();
            var friendshipRepository = _unitOfWork.Repository<Friendship>();
            var followRepository = _unitOfWork.Repository<UserFollow>();

            var postCount = await postRepository.CountAsync(new UserPostsCountSpecification(userId));
            var friendCount = await friendshipRepository.CountAsync(new FriendshipsByUserSpecification(userId));
            var followerCount = await followRepository.CountAsync(new FollowersByUserSpecification(userId));
            var followingCount = await followRepository.CountAsync(new FollowingByUserSpecification(userId));

            return new ProfileStatsDTO
            {
                PostCount = postCount,
                FriendCount = friendCount,
                FollowerCount = followerCount,
                FollowingCount = followingCount
            };
        }

        private static ProfileDTO ToProfileDto(ApplicationUser user, ProfileStatsDTO stats)
        {
            return new ProfileDTO
            {
                UserId = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                FullName = $"{user.FirstName} {user.LastName}".Trim(),
                Email = user.Email ?? string.Empty,
                PhoneNumber = user.PhoneNumber,
                AvatarUrl = user.AvatarUrl,
                Bio = user.Bio,
                DateOfBirth = user.DateOfBirth,
                Gender = user.Gender,
                Address = user.Address,
                JoinedOn = user.CreatedOn,
                Stats = stats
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
