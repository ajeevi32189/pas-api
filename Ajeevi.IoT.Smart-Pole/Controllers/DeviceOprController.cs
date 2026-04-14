using Ajeevi.IoT.Smart_Pole.Services;
using Ajeevi.IoT.Smart_Pole.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Ajeevi.IoT.Smart_Pole.Controllers
{
    [Route("api/devices")]
    [ApiController]
    public class DeviceOprController : ControllerBase
    {
        private readonly IDeviceService _deviceService;

        public DeviceOprController(IDeviceService deviceService)
        {
            _deviceService = deviceService;
        }

        [HttpGet("get-vmd")]
        public async Task<IActionResult> GetVmdData(int pageNumber = 1, int pageSize = 10)
        {
            var vmdData = await _deviceService.GetAllDeviceDetails(pageNumber, pageSize);
            if (vmdData == null)
            {
                return Ok("No VMD data available.");
            }
            return Ok(vmdData);
        }


        [HttpGet("schedule-details")]
        public async Task<IActionResult> GetScheduleDetails([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            var pagedSchedules = await _deviceService.GetScheduleDetailsAsync(pageNumber, pageSize);
            if (pagedSchedules == null)
            {
                return Ok("No schedule data available.");
            }
            return Ok(pagedSchedules);
        }
    }
}
