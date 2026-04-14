using Ajeevi.IoT.Smart_Pole.DTOs;
using Ajeevi.IoT.Smart_Pole.Models;
using Ajeevi.IoT.Smart_Pole.Services;
using Ajeevi.IoT.Smart_Pole.Services.Interfaces;
using CsvHelper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;
using System.Security.Claims;
using System.Text;

namespace Ajeevi.IoT.Smart_Pole.Controllers
{
    [Route("api/[controller]")]
    [ApiController, Authorize]
    public class DeviceController : ControllerBase
    {
        private readonly IDeviceService _deviceService;

        public DeviceController(IDeviceService deviceService)
        {
            _deviceService = deviceService;
        }

        [HttpGet("GetAllDevice")]
        public async Task<IActionResult> GetAllDevices()
        {
            try
            {
                var role = User.FindFirst(ClaimTypes.Role)!.Value;
                var userId = long.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
                var devices = await _deviceService.GetAllDeviceAsync(role, userId);
                if (devices == null || devices.Count == 0)
                {
                    return Ok("No available device.");
                }
                return Ok(devices);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("GetDeviceById")]
        public async Task<IActionResult> GetDeviceById(long deviceId)
        {
            try
            {
                var role = User.FindFirst(ClaimTypes.Role)!.Value;
                var userId = long.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
                if (deviceId <= 0)
                {
                    return BadRequest("Invalid device ID.");
                }

                var device = await _deviceService.GetDeviceByIdAsync(deviceId, role, userId);
                return Ok(device);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal Server Error:{ex.Message}");
            }
            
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
                long userId = long.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
                var role = User.FindFirst(ClaimTypes.Role)!.Value;
                var devices = await _deviceService.GetDeviceByDeviceType(deviceType, role, userId);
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

        [HttpGet("get-devices-by-user-id")]
        public async Task<IActionResult> GetDevicesByUserId([FromQuery] long userId)
        {
            try
            {
                var devices = await _deviceService.GetDeviceByDevicePType(userId);
                if (devices == null)
                {
                    return NotFound($"No devices found for user ID {userId}.");
                }
                return Ok(devices);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal Server Error:{ex.Message}");
            }

        }

        [HttpPost("AddDevice")]
        public async Task<IActionResult> AddDevice([FromBody] CreateDeviceDto device)
        {
            try
            {
                if (device == null)
                {
                    return BadRequest("Device data is null.");
                }
                var role = User.FindFirst(ClaimTypes.Role)!.Value;

                var newDevice = await _deviceService.AddDeviceAsync(device, role);
                return Ok(newDevice);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal Server Error:{ex.Message}");
            }
            
        }

        [HttpPut("UpdateDevice/{id}")]
        public async Task<ActionResult> UpdateDevice(long id, [FromBody] UpdateDeviceDto device)
        {
            try
            {
                if (device == null)
                {
                    return BadRequest("Device data is invalid.");
                }
                var role = User.FindFirst(ClaimTypes.Role)!.Value;
                var updatedDevice = await _deviceService.UpdateDeviceAsync(id, device, role);
                if (updatedDevice == null)
                {
                    return NotFound($"Device with ID {id} not found.");
                }
                return Ok(updatedDevice);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal Server Error:{ex.Message}");
            }
            
        }

        [HttpDelete("{deviceId}")]
        public async Task<ActionResult> DeleteDevice(long deviceId)
        {
            try
            {
                var role = User.FindFirst(ClaimTypes.Role)!.Value;
                var result = await _deviceService.DeleteDeviceAsync(deviceId, role);
                if (result == false)
                {
                    return NotFound($"Device with ID {deviceId} not found.");
                }
                return Ok($"Device with ID {deviceId} deleted successfully.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal Server Error:{ex.Message}");
            }
            
        }

        [HttpGet("export-data")]
        public IActionResult ExportData()
        {
            try
            {
                var role = User.FindFirst(ClaimTypes.Role)!.Value;
                var userId = long.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
                var data = _deviceService.ExportData(role, userId);
                using var writer = new StringWriter();
                using var csv = new CsvWriter(writer, new CsvHelper.Configuration.CsvConfiguration(CultureInfo.InvariantCulture));
                csv.WriteRecords(data);
                var csvContent = writer.ToString();

                return File(Encoding.UTF8.GetBytes(csvContent), "text/csv", $"device-{DateTime.Now.ToString("yyyy-MM-dd")}.csv");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal Server Error:{ex.Message}");
            }
        }

        [HttpPost("import-data")]
        public IActionResult ImportData(IFormFile file)
        {
            try
            {
                var role = User.FindFirst(ClaimTypes.Role)!.Value;
                using (var reader = new StreamReader(file.OpenReadStream()))
                {
                    int rowNumber = 0;
                    int addEntry = 0;
                    int updateEntry = 0;

                    while (!reader.EndOfStream)
                    {
                        var line = reader.ReadLine();
                        rowNumber++;
                        if (rowNumber == 1) continue;
                        var values = line.Split(','); // Assuming CSV is comma-separated

                        try
                        {
                            CreateDeviceDto item = new CreateDeviceDto();

                            item.Name = values[0];
                            item.DeviceCode = values[1];
                            item.Template = values[2];
                            item.MACAddress = values[3];
                            item.IMEI = values[4];
                            item.IPAddress = values[5];
                            item.DeviceStatus = values[6];
                            item.DeviceType = values[7];
                            item.LastUpdate = Tools.GetValidDateTime(values[8]);
                            item.DeviceId = Tools.GetValidLong(values[9]);
                            item.Status = Tools.GetStatusFromActiveString(values[10]);
                            item.RegDate = Tools.GetValidDateTime(values[11]) ?? DateTime.Now;
                            item.AddressId = Tools.GetValidLong(values[12])?? 0;
                            item.ModuleName = values[13];
                            item.Address = values[14];
                            item.Street = values[15];
                            item.Landmark = values[16];
                            item.City = values[17];
                            item.State = values[18];
                            item.PinCode = Tools.GetValidInteger(values[19]);
                            item.Latitude = Tools.GetValidDecimal(values[20]);
                            item.Longitude = Tools.GetValidDecimal(values[21]);
                            item.AddressType = values[22];
                            var ast = _deviceService.AddDeviceAsync(item, role);

                            addEntry++;
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Error at row {rowNumber}: {ex.Message}");
                        }
                    }
                    return Ok(new { message = $"{addEntry} records imported." });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred: {ex.Message}");
            }
        }
    }
}
