using Ajeevi.IoT.Smart_Pole.DTOs;
using Ajeevi.IoT.Smart_Pole.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Ajeevi.IoT.Smart_Pole.Controllers
{
    [Route("api/activity-logs")]
    [ApiController, Authorize]
    public class ActivityLogController : ControllerBase
    {
        private readonly IActivityLogService _activityLogService;
        public ActivityLogController(IActivityLogService activityLogService)
        {
            _activityLogService = activityLogService;
        }

        [HttpGet("user-logs"), AllowAnonymous]
        public async Task<IActionResult> GetActivityLogs(int pageNumber = 1, int pageSize = 10)
        {
            long userId = long.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var role = User.FindFirst(ClaimTypes.Role)!.Value;
            var logs = await _activityLogService.GetActivityLogsAsync(pageNumber, pageSize, role, userId);
            if (logs == null)
            {
                return Ok("No available activity logs found.");
            }
            return Ok(logs);
        }

        [HttpPost("log-login")]
        [AllowAnonymous]
        public async Task<IActionResult> LogLogin([FromBody] ActivityLogDto log)
        {
            var result = await _activityLogService.LogLoginAsync(log);
            if (result == null)
            {
                return BadRequest("Failed to log activity.");
            }
            return Ok(result);
        }

        [HttpPost("any-activity"), AllowAnonymous]
        public async Task<IActionResult> LogAnyActivity([FromBody] ActivityLogDto1 log)
        {
            var result = await _activityLogService.AnyActivityLogs(log);
            if (result == null)
            {
                return BadRequest("Failed to log activity.");
            }
            return Ok(result);
        }

        [HttpGet("all-activity-logs"), AllowAnonymous]
        public async Task<IActionResult> GetAllActivityLogs(int pageNumber = 1, int pageSize = 10)
        {
            var logs = await _activityLogService.GetAllActivityLogsAsync(pageNumber, pageSize);
            if (logs == null)
            {
                return Ok("No available activity logs found.");
            }
            return Ok(logs);
        }

        [HttpDelete("all-logs-delete")]
        public async Task<IActionResult> DeleteAllActivityLogs()
        {
            var role = User.FindFirst(ClaimTypes.Role)!.Value;
            var results = await _activityLogService.RemoveAllActivitiesAsync(role);
            if (results == null)
            {
                return NotFound();
            }
            return Ok("Activity Logs deleted successfully.");
        }
    }
}
