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
    public class ReportController : ControllerBase
    {
        private readonly IReportService _reportService;

        public ReportController(IReportService reportService)
        {
            _reportService = reportService;
        }

        [HttpPost]
        public async Task<ActionResult<CreatePostReportRes>> CreatePostReport([FromBody] CreatePostReportReq request)
        {
            try
            {
                var currentUserId = GetCurrentUserId();
                var result = await _reportService.CreatePostReport(currentUserId, request);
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

        [HttpGet]
        public async Task<ActionResult<GetPostReportsRes>> GetMyReports()
        {
            var currentUserId = GetCurrentUserId();
            var result = await _reportService.GetMyReports(currentUserId);
            return Ok(result);
        }

        [HttpGet]
        public async Task<ActionResult<GetPostReportsRes>> GetPendingReports()
        {
            var result = await _reportService.GetPendingReports();
            return Ok(result);
        }

        [HttpPut("{reportId:guid}")]
        public async Task<ActionResult<ProcessPostReportRes>> Process(Guid reportId, [FromBody] ProcessPostReportReq request)
        {
            try
            {
                var currentUserId = GetCurrentUserId();
                var result = await _reportService.ProcessReport(currentUserId, reportId, request);
                return Ok(result);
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
