using Ajeevi.IoT.Smart_Pole.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Ajeevi.IoT.PAS.Controllers
{
    [Route("api/database")]
    [ApiController]
    public class DatabaseController : ControllerBase
    {
        private readonly DatabaseService _databaseService;
        public DatabaseController(DatabaseService databaseService)
        {
            _databaseService = databaseService;
        }

        [HttpGet("create-db-schema")]
        public IActionResult CreateDB()
        {
            var rData = _databaseService.CreateDB();
            if (rData == "Success")
            {
                return Ok(rData);
            }
            else
            {
                return BadRequest(rData);
            }
        }
    }
}
