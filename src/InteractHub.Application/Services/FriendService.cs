using InteractHub.Application.Core.Services;
using InteractHub.Application.Interfaces;
using InteractHub.Application.Models.DTOs;
using InteractHub.Application.Models.Responses;
using InteractHub.Domain.Core.Repositories;
using InteractHub.Domain.Core.Specifications;
using InteractHub.Domain.Entities;
using InteractHub.Domain.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace InteractHub.Application.Services
{
    public class FriendService : IFriendService
    {
        private const int MaxFriendsPerUser = 5000;
        private const bool AutoFollowWhenAcceptFriendRequest = true;

        private readonly IUnitOfWork _unitOfWork;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly INotificationService _notificationService;
        private readonly ILoggerService _loggerService;

        public FriendService(
            IUnitOfWork unitOfWork,
            UserManager<ApplicationUser> userManager,
            INotificationService notificationService,
            ILoggerService loggerService)
        {
            _unitOfWork = unitOfWork;
            _userManager = userManager;
            _notificationService = notificationService;
            _loggerService = loggerService;
        }

        public async Task<SendFriendRequestRes> SendFriendRequest(Guid currentUserId, Guid targetUserId)
        {
            ValidateTargetUser(currentUserId, targetUserId);
            await EnsureUserExists(targetUserId);

            var friendshipRepository = _unitOfWork.Repository<Friendship>();
            var requestRepository = _unitOfWork.Repository<FriendRequest>();

            await EnsureCanCreateFriendRequest(currentUserId, targetUserId, friendshipRepository, requestRepository);

            var request = new FriendRequest
            {
                Id = Guid.NewGuid(),
                RequesterId = currentUserId,
                AddresseeId = targetUserId,
                Status = FriendRequestStatus.Pending,
                CreatedBy = currentUserId
            };

            await requestRepository.AddAsync(request);
            await _unitOfWork.SaveChangesAsync();

            await _notificationService.SendNotificationAsync(
                targetUserId,
                currentUserId,
                NotificationType.FriendRequest,
                "Bạn có một lời mời kết bạn mới.",
                "/friend/requests");

            var userMap = await BuildUserMap(new[] { currentUserId, targetUserId });
            _loggerService.LogInfo($"User {currentUserId} sent friend request to {targetUserId}");

            return new SendFriendRequestRes
            {
                Message = "Gửi lời mời kết bạn thành công.",
                Data = ToFriendRequestDto(request, userMap)
            };
        }

        public async Task<bool> CancelFriendRequest(Guid currentUserId, Guid requestId)
        {
            var requestRepository = _unitOfWork.Repository<FriendRequest>();
            var request = await requestRepository.FirstOrDefaultAsync(new FriendRequestByIdSpecification(requestId));
            if (request == null || request.RequesterId != currentUserId || request.Status != FriendRequestStatus.Pending)
            {
                return false;
            }

            request.Status = FriendRequestStatus.Cancelled;
            request.RespondedBy = currentUserId;
            request.RespondedOn = DateTimeOffset.UtcNow;
            request.LastModifiedBy = currentUserId;

            requestRepository.Update(request);
            await _unitOfWork.SaveChangesAsync();

            _loggerService.LogInfo($"User {currentUserId} cancelled friend request {requestId}");
            return true;
        }

        public async Task<bool> AcceptFriendRequest(Guid currentUserId, Guid requestId)
        {
            var requestRepository = _unitOfWork.Repository<FriendRequest>();
            var friendshipRepository = _unitOfWork.Repository<Friendship>();
            var request = await requestRepository.FirstOrDefaultAsync(new FriendRequestByIdSpecification(requestId));
            if (request == null || request.AddresseeId != currentUserId || request.Status != FriendRequestStatus.Pending)
            {
                return false;
            }

            var followRepository = _unitOfWork.Repository<UserFollow>();
            await _unitOfWork.ExecuteInTransactionAsync(async () =>
            {
                await EnsureCanAddFriend(request.RequesterId, friendshipRepository);
                await EnsureCanAddFriend(request.AddresseeId, friendshipRepository);

                request.Status = FriendRequestStatus.Accepted;
                request.RespondedBy = currentUserId;
                request.RespondedOn = DateTimeOffset.UtcNow;
                request.LastModifiedBy = currentUserId;
                requestRepository.Update(request);

                var firstDirection = await friendshipRepository.FirstOrDefaultAsync(
                    new FriendshipByUsersSpecification(request.RequesterId, request.AddresseeId));
                if (firstDirection == null)
                {
                    await friendshipRepository.AddAsync(new Friendship
                    {
                        Id = Guid.NewGuid(),
                        UserId = request.RequesterId,
                        FriendUserId = request.AddresseeId,
                        CreatedOn = DateTimeOffset.UtcNow
                    });
                }

                var secondDirection = await friendshipRepository.FirstOrDefaultAsync(
                    new FriendshipByUsersSpecification(request.AddresseeId, request.RequesterId));
                if (secondDirection == null)
                {
                    await friendshipRepository.AddAsync(new Friendship
                    {
                        Id = Guid.NewGuid(),
                        UserId = request.AddresseeId,
                        FriendUserId = request.RequesterId,
                        CreatedOn = DateTimeOffset.UtcNow
                    });
                }

                if (AutoFollowWhenAcceptFriendRequest)
                {
                    await EnsureFollowRelationship(request.RequesterId, request.AddresseeId, followRepository);
                    await EnsureFollowRelationship(request.AddresseeId, request.RequesterId, followRepository);
                }

                await _unitOfWork.SaveChangesAsync();
            });

            _loggerService.LogInfo($"User {currentUserId} accepted friend request {requestId}");

            await _notificationService.SendNotificationAsync(
                request.RequesterId,
                currentUserId,
                NotificationType.AcceptFriend,
                "Lời mời kết bạn của bạn đã được chấp nhận.",
                "/friends");
            return true;
        }

        public async Task<bool> RejectFriendRequest(Guid currentUserId, Guid requestId)
        {
            var requestRepository = _unitOfWork.Repository<FriendRequest>();
            var request = await requestRepository.FirstOrDefaultAsync(new FriendRequestByIdSpecification(requestId));
            if (request == null || request.AddresseeId != currentUserId || request.Status != FriendRequestStatus.Pending)
            {
                return false;
            }

            request.Status = FriendRequestStatus.Rejected;
            request.RespondedBy = currentUserId;
            request.RespondedOn = DateTimeOffset.UtcNow;
            request.LastModifiedBy = currentUserId;

            requestRepository.Update(request);
            await _unitOfWork.SaveChangesAsync();

            _loggerService.LogInfo($"User {currentUserId} rejected friend request {requestId}");
            return true;
        }

        public async Task<GetFriendRequestsRes> GetPendingReceivedRequests(Guid currentUserId)
        {
            var requestRepository = _unitOfWork.Repository<FriendRequest>();
            var requests = await requestRepository.ListAsync(new PendingFriendRequestsReceivedSpecification(currentUserId));
            var userMap = await BuildUserMap(requests.SelectMany(x => new[] { x.RequesterId, x.AddresseeId }).Distinct());

            return new GetFriendRequestsRes
            {
                Data = requests.Select(x => ToFriendRequestDto(x, userMap)).ToList()
            };
        }

        public async Task<GetFriendRequestsRes> GetPendingSentRequests(Guid currentUserId)
        {
            var requestRepository = _unitOfWork.Repository<FriendRequest>();
            var requests = await requestRepository.ListAsync(new PendingFriendRequestsSentSpecification(currentUserId));
            var userMap = await BuildUserMap(requests.SelectMany(x => new[] { x.RequesterId, x.AddresseeId }).Distinct());

            return new GetFriendRequestsRes
            {
                Data = requests.Select(x => ToFriendRequestDto(x, userMap)).ToList()
            };
        }

        public async Task<GetFriendsRes> GetFriends(Guid currentUserId)
        {
            var friendshipRepository = _unitOfWork.Repository<Friendship>();
            var friendships = await friendshipRepository.ListAsync(new FriendshipsByUserSpecification(currentUserId));
            var friendIds = friendships.Select(x => x.FriendUserId).Distinct();
            var userMap = await BuildUserMap(friendIds);

            return new GetFriendsRes
            {
                Data = friendships
                    .Where(x => userMap.ContainsKey(x.FriendUserId))
                    .Select(x => new FriendUserDTO
                    {
                        UserId = x.FriendUserId,
                        FullName = userMap[x.FriendUserId].FullName,
                        Email = userMap[x.FriendUserId].Email,
                        Since = x.CreatedOn
                    })
                    .ToList()
            };
        }

        public async Task<bool> RemoveFriend(Guid currentUserId, Guid targetUserId)
        {
            ValidateTargetUser(currentUserId, targetUserId);

            var friendshipRepository = _unitOfWork.Repository<Friendship>();
            var firstDirection = await friendshipRepository.FirstOrDefaultAsync(
                new FriendshipByUsersSpecification(currentUserId, targetUserId));
            var secondDirection = await friendshipRepository.FirstOrDefaultAsync(
                new FriendshipByUsersSpecification(targetUserId, currentUserId));

            if (firstDirection == null && secondDirection == null)
            {
                return false;
            }

            if (firstDirection != null)
            {
                friendshipRepository.Delete(firstDirection);
            }

            if (secondDirection != null)
            {
                friendshipRepository.Delete(secondDirection);
            }

            await _unitOfWork.SaveChangesAsync();
            _loggerService.LogInfo($"User {currentUserId} removed friend {targetUserId}");
            return true;
        }

        public async Task<bool> Follow(Guid currentUserId, Guid targetUserId)
        {
            ValidateTargetUser(currentUserId, targetUserId);
            await EnsureUserExists(targetUserId);

            var followRepository = _unitOfWork.Repository<UserFollow>();
            var existing = await followRepository.FirstOrDefaultAsync(
                new UserFollowByUsersSpecification(currentUserId, targetUserId));
            if (existing != null)
            {
                return false;
            }

            await followRepository.AddAsync(new UserFollow
            {
                Id = Guid.NewGuid(),
                FollowerId = currentUserId,
                FollowingId = targetUserId,
                CreatedOn = DateTimeOffset.UtcNow
            });
            await _unitOfWork.SaveChangesAsync();

            _loggerService.LogInfo($"User {currentUserId} followed user {targetUserId}");

            await _notificationService.SendNotificationAsync(
                targetUserId,
                currentUserId,
                NotificationType.Follow,
                "Có người vừa theo dõi bạn.",
                "/followers");
            return true;
        }

        public async Task<bool> Unfollow(Guid currentUserId, Guid targetUserId)
        {
            ValidateTargetUser(currentUserId, targetUserId);

            var followRepository = _unitOfWork.Repository<UserFollow>();
            var existing = await followRepository.FirstOrDefaultAsync(
                new UserFollowByUsersSpecification(currentUserId, targetUserId));
            if (existing == null)
            {
                return false;
            }

            followRepository.Delete(existing);
            await _unitOfWork.SaveChangesAsync();

            _loggerService.LogInfo($"User {currentUserId} unfollowed user {targetUserId}");
            return true;
        }

        public async Task<GetFollowUsersRes> GetFollowers(Guid currentUserId)
        {
            var followRepository = _unitOfWork.Repository<UserFollow>();
            var followers = await followRepository.ListAsync(new FollowersByUserSpecification(currentUserId));
            var userIds = followers.Select(x => x.FollowerId).Distinct();
            var userMap = await BuildUserMap(userIds);

            return new GetFollowUsersRes
            {
                Data = followers
                    .Where(x => userMap.ContainsKey(x.FollowerId))
                    .Select(x => new FollowUserDTO
                    {
                        UserId = x.FollowerId,
                        FullName = userMap[x.FollowerId].FullName,
                        Email = userMap[x.FollowerId].Email,
                        FollowedOn = x.CreatedOn
                    })
                    .ToList()
            };
        }

        public async Task<GetFollowUsersRes> GetFollowing(Guid currentUserId)
        {
            var followRepository = _unitOfWork.Repository<UserFollow>();
            var following = await followRepository.ListAsync(new FollowingByUserSpecification(currentUserId));
            var userIds = following.Select(x => x.FollowingId).Distinct();
            var userMap = await BuildUserMap(userIds);

            return new GetFollowUsersRes
            {
                Data = following
                    .Where(x => userMap.ContainsKey(x.FollowingId))
                    .Select(x => new FollowUserDTO
                    {
                        UserId = x.FollowingId,
                        FullName = userMap[x.FollowingId].FullName,
                        Email = userMap[x.FollowingId].Email,
                        FollowedOn = x.CreatedOn
                    })
                    .ToList()
            };
        }

        public async Task<GetFriendRelationshipStatusRes> GetRelationshipStatus(Guid currentUserId, Guid targetUserId)
        {
            ValidateTargetUser(currentUserId, targetUserId);
            await EnsureUserExists(targetUserId);

            var friendshipRepository = _unitOfWork.Repository<Friendship>();
            var requestRepository = _unitOfWork.Repository<FriendRequest>();
            var followRepository = _unitOfWork.Repository<UserFollow>();

            var isFriend = await friendshipRepository.FirstOrDefaultAsync(
                new FriendshipByUsersSpecification(currentUserId, targetUserId)) != null;
            var hasPendingFromCurrentUser = await requestRepository.FirstOrDefaultAsync(
                new PendingFriendRequestBetweenUsersSpecification(currentUserId, targetUserId)) != null;
            var hasPendingToCurrentUser = await requestRepository.FirstOrDefaultAsync(
                new PendingFriendRequestBetweenUsersSpecification(targetUserId, currentUserId)) != null;
            var isFollowing = await followRepository.FirstOrDefaultAsync(
                new UserFollowByUsersSpecification(currentUserId, targetUserId)) != null;
            var isFollowedByTargetUser = await followRepository.FirstOrDefaultAsync(
                new UserFollowByUsersSpecification(targetUserId, currentUserId)) != null;

            return new GetFriendRelationshipStatusRes
            {
                Data = new FriendRelationshipStatusDTO
                {
                    TargetUserId = targetUserId,
                    IsFriend = isFriend,
                    HasPendingRequestFromCurrentUser = hasPendingFromCurrentUser,
                    HasPendingRequestToCurrentUser = hasPendingToCurrentUser,
                    IsFollowing = isFollowing,
                    IsFollowedByTargetUser = isFollowedByTargetUser
                }
            };
        }

        private void ValidateTargetUser(Guid currentUserId, Guid targetUserId)
        {
            if (targetUserId == Guid.Empty)
            {
                throw new ArgumentException("targetUserId không hợp lệ.");
            }

            if (currentUserId == targetUserId)
            {
                throw new InvalidOperationException("Không thể thực hiện thao tác với chính mình.");
            }
        }

        private async Task EnsureUserExists(Guid userId)
        {
            var user = await _userManager.Users.FirstOrDefaultAsync(x => x.Id == userId);
            if (user == null)
            {
                throw new KeyNotFoundException("Không tìm thấy người dùng.");
            }
        }

        private async Task EnsureCanCreateFriendRequest(
            Guid currentUserId,
            Guid targetUserId,
            IBaseRepositoryAsync<Friendship> friendshipRepository,
            IBaseRepositoryAsync<FriendRequest> requestRepository)
        {
            var isFriend = await friendshipRepository.FirstOrDefaultAsync(
                new FriendshipByUsersSpecification(currentUserId, targetUserId)) != null;
            if (isFriend)
            {
                throw new InvalidOperationException("Hai người đã là bạn bè.");
            }

            var hasPendingRequest = await requestRepository.FirstOrDefaultAsync(
                new PendingFriendRequestBetweenUsersSpecification(currentUserId, targetUserId)) != null
                || await requestRepository.FirstOrDefaultAsync(
                    new PendingFriendRequestBetweenUsersSpecification(targetUserId, currentUserId)) != null;
            if (hasPendingRequest)
            {
                throw new InvalidOperationException("Đã tồn tại lời mời kết bạn đang chờ giữa hai người dùng.");
            }

            await EnsureCanAddFriend(currentUserId, friendshipRepository);
            await EnsureCanAddFriend(targetUserId, friendshipRepository);
        }

        private static async Task EnsureCanAddFriend(
            Guid userId,
            IBaseRepositoryAsync<Friendship> friendshipRepository)
        {
            var friendCount = await friendshipRepository.CountAsync(new FriendshipsCountByUserSpecification(userId));
            if (friendCount >= MaxFriendsPerUser)
            {
                throw new InvalidOperationException($"Người dùng đã đạt giới hạn {MaxFriendsPerUser} bạn bè.");
            }
        }

        private static async Task EnsureFollowRelationship(
            Guid followerId,
            Guid followingId,
            IBaseRepositoryAsync<UserFollow> followRepository)
        {
            var existingFollow = await followRepository.FirstOrDefaultAsync(
                new UserFollowByUsersSpecification(followerId, followingId));
            if (existingFollow == null)
            {
                await followRepository.AddAsync(new UserFollow
                {
                    Id = Guid.NewGuid(),
                    FollowerId = followerId,
                    FollowingId = followingId,
                    CreatedOn = DateTimeOffset.UtcNow
                });
            }
        }

        private async Task<Dictionary<Guid, (string FullName, string Email)>> BuildUserMap(IEnumerable<Guid> userIds)
        {
            var idList = userIds.Distinct().ToList();
            if (idList.Count == 0)
            {
                return new Dictionary<Guid, (string FullName, string Email)>();
            }

            var users = await _userManager.Users
                .Where(x => idList.Contains(x.Id))
                .ToListAsync();

            return users.ToDictionary(
                x => x.Id,
                x => ($"{x.FirstName} {x.LastName}".Trim(), x.Email ?? string.Empty));
        }

        private static FriendRequestDTO ToFriendRequestDto(
            FriendRequest request,
            IReadOnlyDictionary<Guid, (string FullName, string Email)> userMap)
        {
            userMap.TryGetValue(request.RequesterId, out var requesterInfo);
            userMap.TryGetValue(request.AddresseeId, out var addresseeInfo);

            return new FriendRequestDTO
            {
                Id = request.Id,
                RequesterId = request.RequesterId,
                RequesterName = requesterInfo.FullName ?? string.Empty,
                RequesterEmail = requesterInfo.Email ?? string.Empty,
                AddresseeId = request.AddresseeId,
                AddresseeName = addresseeInfo.FullName ?? string.Empty,
                AddresseeEmail = addresseeInfo.Email ?? string.Empty,
                Status = request.Status,
                StatusText = request.Status.ToString(),
                CreatedOn = request.CreatedOn,
                RespondedOn = request.RespondedOn
            };
        }
    }
}
