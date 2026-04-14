using Ajeevi.IoT.Smart_Pole.DTOs;
using Ajeevi.IoT.Smart_Pole.Models;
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
    public class DeviceDetailController : ControllerBase
    {
        private readonly IDeviceDetailService _deviceDetailService;

        public DeviceDetailController(IDeviceDetailService deviceDetailService)
        {
            _deviceDetailService = deviceDetailService;
        }

        [HttpGet("GetAllDeviceDetail")]
        public async Task<IActionResult> GetAllDeviceDetails()
        {
            try
            {
                if (_deviceDetailService == null)
                {
                    return NotFound("Device detail service is not available.");
                }
                var role = User.FindFirst(ClaimTypes.Role)!.Value;
                long userId = long.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
                var deviceDetails = await _deviceDetailService.GetAllDeviceDetailsAsync(role, userId);
                if (deviceDetails == null || deviceDetails.Count == 0)
                {
                    return Ok("No available device details.");
                }
                return Ok(deviceDetails);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.ToString() });
            }
        }

        [HttpGet("GetDeviceDetailById/{id}")]
        public async Task<IActionResult> GetDeviceDetailById(long id)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest("Invalid device detail ID.");
                }
                var deviceDetail = await _deviceDetailService.GetDeviceDetailByIdAsync(id);
                if (deviceDetail == null)
                {
                    return NotFound($"Device detail with ID {id} not found.");
                }
                return Ok(deviceDetail);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.ToString() });
            }
        }

        [HttpGet("GetDeviceDetailByDeviceType/{deviceType}")]
        public async Task<IActionResult> GetDeviceDetailByDeviceType(string deviceType)
        {
            try
            {
                var role = User.FindFirst(ClaimTypes.Role)!.Value;
                long userId = long.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

                var deviceDetails = await _deviceDetailService.GetDeviceDetailByDeviceTypeAsync(deviceType, role, userId);
                if (deviceDetails == null)
                {
                    return NotFound($"Device details with DeviceType {deviceType} not found.");
                }
                return Ok(deviceDetails);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.ToString() });
            }
        }

        [HttpGet("GetDeviceDetailByDeviceCode/{DeviceCode}")]
        public async Task<IActionResult> GetDeviceDetailByDeviceCode(string DeviceCode)
        {
            try
            {
                var deviceDetail = await _deviceDetailService.GetDeviceDetailByDeviceCodeAsync(DeviceCode);
                if (deviceDetail == null)
                {
                    return NotFound($"Device detail with DeviceCode {DeviceCode} not found.");
                }
                return Ok(deviceDetail);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.ToString() });
            }
        }

        [HttpPost("AddDeviceDetail")]
        public async Task<IActionResult> AddDeviceDetail([FromBody] tbl_DeviceDtos deviceDetail)
        {
            try
            {
                if (deviceDetail == null)
                {
                    return BadRequest("Device detail cannot be null.");
                }

                var role = User.FindFirst(ClaimTypes.Role)!.Value;
                long userId = long.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
                var newDeviceDetail = await _deviceDetailService.AddDeviceDetailAsync(deviceDetail, role, userId);

                var htmldata = await _deviceDetailService.UpdateHTMLContent(newDeviceDetail.DeviceId, newDeviceDetail.DeviceData, role);

                return Ok(new
                {
                    Message = "Device detail added successfully",
                    HTMLFileStatus = htmldata,
                    Data = newDeviceDetail
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.ToString() });
            }
        }

        [HttpPut("UpdateDeviceDetail")]
        public async Task<IActionResult> UpdateDeviceDetail([FromBody] tbl_DeviceDtos deviceDetail)
        {
            try
            {
                if (deviceDetail == null || deviceDetail.Id <= 0)
                {
                    return BadRequest("Invalid device detail.");
                }
                var role = User.FindFirst(ClaimTypes.Role)!.Value;
                var updatedDeviceDetail = await _deviceDetailService.UpdateDeviceDetailAsync(deviceDetail, role);
                var htmldata = await _deviceDetailService.UpdateHTMLContent(deviceDetail.DeviceId, deviceDetail.DeviceData, role);

                return Ok(updatedDeviceDetail);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.ToString() });
            }
        }

        [HttpDelete("DeleteDeviceDetail/{id}")]
        public async Task<IActionResult> DeleteDeviceDetail(long id)
        {
            try
            {
                var role = User.FindFirst(ClaimTypes.Role)!.Value;
                var result = await _deviceDetailService.DeleteDeviceDetailAsync(id, role);
                if (result)
                {
                    return Ok($"Device detail with ID {id} deleted successfully.");
                }
                return NotFound($"Device detail with ID {id} not found.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.ToString() });
            }
        }

        [HttpGet("export-data")]
        public IActionResult ExportData()
        {
            try
            {
                var data = _deviceDetailService.ExportData();
                using var writer = new StringWriter();
                using var csv = new CsvWriter(writer, new CsvHelper.Configuration.CsvConfiguration(CultureInfo.InvariantCulture));
                csv.WriteRecords(data);
                var csvContent = writer.ToString();

                return File(Encoding.UTF8.GetBytes(csvContent), "text/csv", $"device-details-{DateTime.Now.ToString("yyyy-MM-dd")}.csv");
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.ToString() });
            }
        }

        [HttpPost("import-data")]
        public IActionResult ImportData(IFormFile file)
        {
            try
            {
                var role = User.FindFirst(ClaimTypes.Role)!.Value;
                long userId = long.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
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
                            tbl_DeviceDtos item = new tbl_DeviceDtos();

                            item.Id = Tools.GetValidLong(values[0]) ?? 0; // Convert to full integer
                            item.DeviceCode = values[1];
                            item.DeviceId = Tools.GetValidLong(values[2]) ?? 0;
                            item.DeviceData = values[3];
                            item.Status = Tools.GetStatusFromActiveString(values[4]);
                            item.RegDate = Tools.GetValidDateTime(values[5]) ?? DateTime.Now;

                            var ast = _deviceDetailService.AddDeviceDetailAsync(item, role, userId);

                            addEntry++;
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Error at row {rowNumber}: {ex.Message}");
                        }
                    }
                    return Ok(new { message = $"{addEntry} records imported and {updateEntry} records updated and {rowNumber - (addEntry + updateEntry + 1)} are duplicates or with wrong data" });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.ToString() });
            }
        }
    }
}
