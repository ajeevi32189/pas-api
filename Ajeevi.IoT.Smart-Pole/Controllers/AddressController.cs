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
    public class AddressController : ControllerBase
    {
        private readonly IAddressService _addressService;

        public AddressController(IAddressService addressService)
        {
            _addressService = addressService;
        }

        [HttpGet("GetAllAddress")]
        public async Task<IActionResult> GetAllAddress()
        {
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            string userIdStr = Convert.ToString(userId);
            var addresses = await _addressService.GetAllAddressAsync(role, userIdStr);
            if (addresses == null || addresses.Count == 0)
            {
                return Ok("No available address.");
            }
            return Ok(addresses);
        }

        [HttpGet("GetAddressById/{id}")]
        public async Task<IActionResult> GetAddressById([FromQuery] long id)
        {
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var address = await _addressService.GetAddressByIdAsync(id, role, userId);
            if (address == null)
            {
                return NotFound($"Address with ID {id} not found.");
            }
            return Ok(address);
        }

        [HttpPost("AddAddress")]
        public async Task<IActionResult> AddAddress([FromBody] tbl_Address address)
        {
            if (address == null)
            {
                return BadRequest("Address cannot be null.");
            }
            var newAddress = await _addressService.AddAddressAsync(address);
            return CreatedAtAction(nameof(GetAddressById), new { id = newAddress.Id }, newAddress);
        }

        [HttpPut("UpdateAddress")]
        public async Task<IActionResult> UpdateAddress([FromBody] tbl_Address address)
        {
            if (address == null)
            {
                return BadRequest("Address cannot be null.");
            }
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            var updatedAddress = await _addressService.UpdateAddressAsync(address, role);
            return Ok(updatedAddress);
        }

        [HttpDelete("DeleteAddress/{id}")]
        public async Task<IActionResult> DeleteAddress(long id)
        {
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            var result = await _addressService.DeleteAddressAsync(id, role);
            if (result)
            {
                return Ok($"Address ID {id} deleted successfully.");
            }
            else
            {
                return NotFound($"Address with ID {id} not found.");
            }
        }

        [HttpGet("export-data")]
        public IActionResult ExportData()
        {
            var data = _addressService.ExportData();
            using var writer = new StringWriter();
            using var csv = new CsvWriter(writer, new CsvHelper.Configuration.CsvConfiguration(CultureInfo.InvariantCulture));
            csv.WriteRecords(data);
            var csvContent = writer.ToString();

            return File(Encoding.UTF8.GetBytes(csvContent), "text/csv", $"address-{DateTime.Now.ToString("yyyy-MM-dd")}.csv");
        }

        [HttpPost("import-data")]
        public IActionResult ImportData(IFormFile file)
        {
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
                        tbl_Address item = new tbl_Address();

                        item.Id = Tools.GetValidLong(values[0]) ?? 0; // Convert to full integer
                        item.ModuleName = values[1];
                        item.ModuleId = Tools.GetValidLong(values[2]) ?? 0;
                        item.Address = values[3];
                        item.Street = values[4];
                        item.Landmark = values[5];
                        item.City = values[6];
                        item.State = values[7];
                        item.PinCode = values[8] != "" ? Tools.GetValidInteger(values[8]) : null;
                        item.Latitude = Tools.GetValidDecimal(values[9]);
                        item.Longitude = Tools.GetValidDecimal(values[10]);
                        item.AddressType = values[11];
                        item.Status = Tools.GetStatusFromActiveString(values[12]);
                        item.RegDate = Tools.GetValidDateTime(values[13]) ?? DateTime.Now;
                        var ast = _addressService.AddAddressAsync(item);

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
    }
}
