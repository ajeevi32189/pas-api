using Ajeevi.IoT.Smart_Pole.DTOs;
using Ajeevi.IoT.Smart_Pole.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Ajeevi.IoT.Smart_Pole.Controllers
{
    [Route("api/schedules")]
    [ApiController,Authorize]
    public class ScheduleController : ControllerBase
    {
        private readonly IScheduleService _scheduleService;
        public ScheduleController(IScheduleService scheduleService)
        {
            _scheduleService = scheduleService;
        }

        //[HttpGet]
        //public async Task<IActionResult> GetAllSchedules()
        //{
        //    var schedules = await _scheduleService.GetSchedulesAsync();
        //    if (schedules == null || schedules.Count == 0)
        //    {
        //        return Ok("No available schedules.");
        //    }
        //    return Ok(schedules);
        //}

        [HttpGet]
        public async Task<IActionResult> GetAllSchedules()
        {
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(role) || string.IsNullOrEmpty(userIdClaim))
                return Unauthorized("Invalid token");

            long userId = long.Parse(userIdClaim);

            var schedules = await _scheduleService.GetSchedulesAsync(role, userId);

            if (schedules == null || schedules.Count == 0)
                return Ok("No available schedules.");

            return Ok(schedules);
        }

        [HttpGet("{id:long}")]
        public async Task<IActionResult> GetScheduleById(long id)
        {
            var schedule = await _scheduleService.GetScheduleByIdAsync(id);
            if (schedule == null)
            {
                return NotFound($"Schedule log with ID {id} not found.");
            }
            return Ok(schedule);
        }

        //[HttpPost]
        //public async Task<IActionResult> AddScheduleAsync([FromBody] ScheduleDto scheduleDto)
        //{
        //    var role = User.FindFirst(ClaimTypes.Role)!.Value;
        //    var createSchedule = await _scheduleService.AddScheduleAsync(scheduleDto, role);
        //    return Ok(createSchedule);
        //}

        [HttpPost]
        public async Task<IActionResult> AddScheduleAsync([FromBody] ScheduleDto scheduleDto)
        {
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(role) || string.IsNullOrEmpty(userIdClaim))
                return Unauthorized("Invalid token");

            long userId = long.Parse(userIdClaim);

            var createSchedule = await _scheduleService
                .AddScheduleAsync(scheduleDto, role, userId);

            return Ok(createSchedule);
        }

        [HttpPut("{id:long}")]
        public async Task<IActionResult> UpdateScheduleAsync(long id, [FromBody] ScheduleDto scheduleDto)
        {
            var role = User.FindFirst(ClaimTypes.Role)!.Value;
            await _scheduleService.UpdateScheduleAsync(id, scheduleDto, role);
            return Ok(scheduleDto);
        }

        [HttpDelete("{id:long}")]
        public async Task<IActionResult> DeleteScheduleAsync(long id)
        {
            var role = User.FindFirst(ClaimTypes.Role)!.Value;
            await _scheduleService.DeleteScheduleAsync(id, role);
            return Ok($"Schedule Id {id} deleted successfully");
        }
    }
}
