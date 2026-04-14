using Ajeevi.IoT.Smart_Pole.DTOs;
using Ajeevi.IoT.Smart_Pole.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Ajeevi.IoT.Smart_Pole.Controllers
{
    [Route("api/vmd-logs")]
    [ApiController]
    public class LogsController : ControllerBase
    {
        private readonly ILogService _logService;
        public LogsController(ILogService logService)
        {
            _logService = logService;
        }

        [HttpGet("get-logs")]
        public async Task<IActionResult> GetLogs(int pageNumber = 1, int pageSize = 10, long? vmd_id = null, string? search = null)
        {
            var logs = await _logService.GetLogListAsync(pageNumber, pageSize, vmd_id, search);
            if (logs == null)
            {
                return Ok("No available logs found.");
            }
            return Ok(logs);
        }
    }
}
