using InteractHub.Application.Interfaces;
using InteractHub.Application.Models.Requests;
using InteractHub.Application.Models.Responses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace InteractHub.WebApi.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/[controller]/[action]")]
    public class FriendController : ControllerBase
    {
        private readonly IFriendService _friendService;

        public FriendController(IFriendService friendService)
        {
            _friendService = friendService;
        }

        [HttpPost]
        public async Task<ActionResult<SendFriendRequestRes>> SendRequest([FromBody] SendFriendRequestReq request)
        {
            try
            {
                var currentUserId = GetCurrentUserId();
                var result = await _friendService.SendFriendRequest(currentUserId, request.TargetUserId);
                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        [HttpPost("{requestId:guid}")]
        public async Task<IActionResult> AcceptRequest(Guid requestId)
        {
            try
            {
                var currentUserId = GetCurrentUserId();
                var accepted = await _friendService.AcceptFriendRequest(currentUserId, requestId);
                if (!accepted)
                {
                    return NotFound(new { message = "Không tìm thấy yêu cầu kết bạn hợp lệ." });
                }

                return Ok(new { message = "Chấp nhận lời mời kết bạn thành công." });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("{requestId:guid}")]
        public async Task<IActionResult> RejectRequest(Guid requestId)
        {
            var currentUserId = GetCurrentUserId();
            var rejected = await _friendService.RejectFriendRequest(currentUserId, requestId);
            if (!rejected)
            {
                return NotFound(new { message = "Không tìm thấy yêu cầu kết bạn hợp lệ." });
            }

            return Ok(new { message = "Đã từ chối lời mời kết bạn." });
        }

        [HttpPost("{requestId:guid}")]
        public async Task<IActionResult> CancelRequest(Guid requestId)
        {
            var currentUserId = GetCurrentUserId();
            var cancelled = await _friendService.CancelFriendRequest(currentUserId, requestId);
            if (!cancelled)
            {
                return NotFound(new { message = "Không tìm thấy lời mời kết bạn đang chờ để hủy." });
            }

            return Ok(new { message = "Hủy lời mời kết bạn thành công." });
        }

        [HttpGet]
        public async Task<ActionResult<GetFriendRequestsRes>> GetPendingReceivedRequests()
        {
            var currentUserId = GetCurrentUserId();
            var result = await _friendService.GetPendingReceivedRequests(currentUserId);
            return Ok(result);
        }

        [HttpGet]
        public async Task<ActionResult<GetFriendRequestsRes>> GetPendingSentRequests()
        {
            var currentUserId = GetCurrentUserId();
            var result = await _friendService.GetPendingSentRequests(currentUserId);
            return Ok(result);
        }

        [HttpGet]
        public async Task<ActionResult<GetFriendsRes>> GetFriends()
        {
            var currentUserId = GetCurrentUserId();
            var result = await _friendService.GetFriends(currentUserId);
            return Ok(result);
        }

        [HttpDelete("{targetUserId:guid}")]
        public async Task<IActionResult> RemoveFriend(Guid targetUserId)
        {
            try
            {
                var currentUserId = GetCurrentUserId();
                var removed = await _friendService.RemoveFriend(currentUserId, targetUserId);
                if (!removed)
                {
                    return NotFound(new { message = "Không tìm thấy quan hệ bạn bè để xóa." });
                }

                return Ok(new { message = "Xóa bạn bè thành công." });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> Follow([FromBody] FollowUserReq request)
        {
            try
            {
                var currentUserId = GetCurrentUserId();
                var followed = await _friendService.Follow(currentUserId, request.TargetUserId);
                if (!followed)
                {
                    return BadRequest(new { message = "Bạn đã theo dõi người dùng này rồi." });
                }

                return Ok(new { message = "Theo dõi thành công." });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> Unfollow([FromBody] FollowUserReq request)
        {
            try
            {
                var currentUserId = GetCurrentUserId();
                var unfollowed = await _friendService.Unfollow(currentUserId, request.TargetUserId);
                if (!unfollowed)
                {
                    return NotFound(new { message = "Bạn chưa theo dõi người dùng này." });
                }

                return Ok(new { message = "Hủy theo dõi thành công." });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<ActionResult<GetFollowUsersRes>> GetFollowers()
        {
            var currentUserId = GetCurrentUserId();
            var result = await _friendService.GetFollowers(currentUserId);
            return Ok(result);
        }

        [HttpGet]
        public async Task<ActionResult<GetFollowUsersRes>> GetFollowing()
        {
            var currentUserId = GetCurrentUserId();
            var result = await _friendService.GetFollowing(currentUserId);
            return Ok(result);
        }

        [HttpGet("{targetUserId:guid}")]
        public async Task<ActionResult<GetFriendRelationshipStatusRes>> GetRelationshipStatus(Guid targetUserId)
        {
            try
            {
                var currentUserId = GetCurrentUserId();
                var result = await _friendService.GetRelationshipStatus(currentUserId, targetUserId);
                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        private Guid GetCurrentUserId()
        {
            var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(userIdValue) || !Guid.TryParse(userIdValue, out var userId))
            {
                throw new UnauthorizedAccessException("Không xác định được người dùng hiện tại.");
            }

            return userId;
        }
    }
}
