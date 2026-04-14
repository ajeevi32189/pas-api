using Ajeevi.IoT.Smart_Pole.Services;
using Ajeevi.IoT.Smart_Pole.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Ajeevi.IoT.Smart_Pole.Controllers
{
    [Route("api/[controller]")]
    [ApiController, Authorize]
    public class DashboardController : ControllerBase
    {
        private readonly IDashboardService _dashboardService;

        public DashboardController(IDashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        [HttpGet("GetDevicesByType")]
        public async Task<IActionResult> GetDevicesByType(string deviceType)
        {
            try
            {
                if (string.IsNullOrEmpty(deviceType))
                {
                    return BadRequest("Device type is required.");
                }
                var role = User.FindFirst(ClaimTypes.Role)?.Value ?? "";
                long userId = long.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

                var devices = await _dashboardService.GetDashboardByTypeAsync(deviceType, role, userId);
                if (devices == null)
                {
                    return NotFound($"No devices found for type {deviceType}.");
                }
                return Ok(devices);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal Server Error:{ex.Message}");
            }
        }
    }
}