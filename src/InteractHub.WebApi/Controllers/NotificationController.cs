using InteractHub.Application.Interfaces;
using InteractHub.Application.Models.Responses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace InteractHub.WebApi.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    public class NotificationController : ControllerBase
    {
        private readonly INotificationService _notificationService;

        public NotificationController(INotificationService notificationService)
        {
            _notificationService = notificationService;
        }

        [HttpGet]
        public async Task<ActionResult<GetNotificationsRes>> GetMyNotifications(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 20)
        {
            var currentUserId = GetCurrentUserId();
            var result = await _notificationService.GetMyNotificationsAsync(currentUserId, pageNumber, pageSize);
            return Ok(result);
        }

        [HttpGet("UnreadCount")]
        public async Task<ActionResult<GetUnreadNotificationCountRes>> GetUnreadCount()
        {
            var currentUserId = GetCurrentUserId();
            var result = await _notificationService.GetUnreadCountAsync(currentUserId);
            return Ok(result);
        }

        [HttpPut("MarkAsRead/{id:guid}")]
        public async Task<IActionResult> MarkAsRead(Guid id)
        {
            var currentUserId = GetCurrentUserId();
            var marked = await _notificationService.MarkAsReadAsync(currentUserId, id);
            if (!marked)
            {
                return NotFound(new { message = "Không tìm thấy thông báo." });
            }

            return Ok(new { message = "Đánh dấu đã đọc thành công." });
        }

        [HttpPut("MarkAllAsRead")]
        public async Task<IActionResult> MarkAllAsRead()
        {
            var currentUserId = GetCurrentUserId();
            var affectedCount = await _notificationService.MarkAllAsReadAsync(currentUserId);
            return Ok(new { message = "Đánh dấu tất cả đã đọc thành công.", affectedCount });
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
