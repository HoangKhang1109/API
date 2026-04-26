using InteractHub.Application.Interfaces;
using InteractHub.Application.Models.Requests;
using InteractHub.Application.Models.Responses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace InteractHub.WebApi.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/[controller]/[action]")]
    public class ProfileController : ControllerBase
    {
        private readonly IProfileService _profileService;

        public ProfileController(IProfileService profileService)
        {
            _profileService = profileService;
        }

        [HttpGet]
        public async Task<ActionResult<GetProfileRes>> GetMyProfile()
        {
            var currentUserId = GetCurrentUserId();
            var result = await _profileService.GetMyProfile(currentUserId);
            return Ok(result);
        }

        [HttpGet("{userId:guid}")]
        public async Task<ActionResult<GetProfileRes>> GetByUserId(Guid userId)
        {
            var result = await _profileService.GetProfileByUserId(userId);
            if (result == null)
            {
                return NotFound(new { message = "Không tìm thấy người dùng." });
            }

            return Ok(result);
        }

        [HttpPut]
        public async Task<ActionResult<UpdateMyProfileRes>> UpdateMyProfile([FromBody] UpdateMyProfileReq request)
        {
            try
            {
                var currentUserId = GetCurrentUserId();
                var result = await _profileService.UpdateMyProfile(currentUserId, request);
                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordReq request)
        {
            try
            {
                var currentUserId = GetCurrentUserId();
                await _profileService.ChangePassword(currentUserId, request);
                return Ok(new { message = "Đổi mật khẩu thành công." });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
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
