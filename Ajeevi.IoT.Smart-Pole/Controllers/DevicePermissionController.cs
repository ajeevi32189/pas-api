using Ajeevi.IoT.Smart_Pole.Models;
using Ajeevi.IoT.Smart_Pole.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Ajeevi.IoT.Smart_Pole.Controllers
{
    [Route("api/device-permission")]
    [ApiController]
    public class DevicePermissionController : ControllerBase
    {
        private readonly IDevicePermissionService _userPermissionService;
        public DevicePermissionController(IDevicePermissionService userPermissionService)
        {
            _userPermissionService = userPermissionService;
        }

        [HttpPost("add")]
        public async Task<IActionResult> AddUserPermission([FromBody] tbl_DevicePermission devicePermission)
        {
            var role = User.FindFirst(ClaimTypes.Role)!.Value;
            var result = await _userPermissionService.AddDevicePermissionAsync(devicePermission, role);
            return Ok(result);
        }

        [HttpGet("get")]
        public async Task<IActionResult> GetUserPermission([FromQuery] int userId)
        {
            var result = await _userPermissionService.GetDevicePermissionAsync(userId);
            return Ok(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllUserPermissions()
        {
            var result = await _userPermissionService.GetAllDevicePermission();
            return Ok(result);
        }

        [HttpDelete("remove")]
        public async Task<IActionResult> RemoveUserPermission([FromQuery] long devicePermissionId)
        {
            var result = await _userPermissionService.RemoveDevicePermissionAsync(devicePermissionId);
            return Ok(result);
        }
    }
}
