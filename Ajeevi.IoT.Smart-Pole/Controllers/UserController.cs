using Ajeevi.IoT.Smart_Pole.Data;
using Ajeevi.IoT.Smart_Pole.Models;
using Ajeevi.IoT.Smart_Pole.Services.Interfaces;
using CsvHelper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using System.Security.Claims;
using System.Text;

namespace Ajeevi.IoT.Smart_Pole.Controllers
{
    [Route("api/[controller]")]
    [ApiController, Authorize]
    public class UserController : ControllerBase
    {
        private readonly IUserService _service;
        private readonly ApplicationDBContext _applicationDbContext;

        public UserController(IUserService userService, ApplicationDBContext applicationDbContext)
        {
            _service = userService;
            _applicationDbContext = applicationDbContext;

        }


        [HttpGet("users")]
        public async Task<IActionResult> GetAllUsers()
        {
            try
            {
                var role = User.FindFirst(ClaimTypes.Role)!.Value;
                var userId = long.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
                var users = await _service.GetAllUserAsync(role, userId);
                if (users == null || users.Count == 0)
                {
                    return Ok("No available users.");
                }
                return Ok(users);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal Server Error:{ex.Message}");
            }
        }

        [HttpGet("user/{id}")]
        public async Task<IActionResult> GetUserById(long id)
        {
            try
            {
                var role = User.FindFirst(ClaimTypes.Role)!.Value;
                var userId = long.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
                var user = await _service.GetUserByIdAsync(id, role, userId);
                if (user == null)
                {
                    return NotFound($"User with ID {id} not found.");
                }
                return Ok(user);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal Server Error:{ex.Message}");
            }
        }

        [HttpPost("user")]
        public async Task<IActionResult> AddUser([FromBody] tbl_User user)
        {
            try
            {
                if (user == null)
                {
                    return BadRequest("User data is null");
                }
                var role = User.FindFirst(ClaimTypes.Role)!.Value;
                var newUser = await _service.AddUserAsync(user, role);
                return CreatedAtAction(nameof(GetUserById), new { id = newUser.Id }, newUser);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal Server Error:{ex.Message}");
            }
        }

        [HttpPut("user")]
        public async Task<IActionResult> UpdateUser([FromBody] tbl_User user)
        {
            try
            {
                if (user == null)
                {
                    return BadRequest("User fields is blank please fill.");
                }
                var role = User.FindFirst(ClaimTypes.Role)!.Value;
                var updatedUser = await _service.UpdateUserAsync(user, role);
                if (updatedUser == null)
                {
                    return NotFound();
                }
                return Ok(updatedUser);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal Server Error:{ex.Message}");
            }
        }

        [HttpDelete("user/{id}")]
        public async Task<IActionResult> DeleteUser(long id)
        {
            try
            {
                var role = User.FindFirst(ClaimTypes.Role)!.Value;
                var user = await _service.DeleteUserAsync(id, role);
                if (user == null)
                {
                    return NotFound();
                }
                return Ok($"User with ID {id} deleted successfully.");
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
                var data = _service.ExportData(role, userId);
                using var writer = new StringWriter();
                using var csv = new CsvWriter(writer, new CsvHelper.Configuration.CsvConfiguration(CultureInfo.InvariantCulture));
                csv.WriteRecords(data);
                var csvContent = writer.ToString();

                return File(Encoding.UTF8.GetBytes(csvContent), "text/csv", $"users-{DateTime.Now.ToString("yyyy-MM-dd")}.csv");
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
                        var values = line.Split(',');

                        try
                        {
                            tbl_User item = new tbl_User();
                            item.Id = Tools.GetValidLong(values[0]) ?? 0;
                            item.Name = values[1];
                            item.Email = values[2];
                            item.Mobile = values[3];
                            item.UserName = values[4];
                            item.Password = values[5];
                            item.Role = values[6];
                            item.Status = Tools.GetStatusFromActiveString(values[7]);
                            item.RegDate = Tools.GetValidDateTime(values[8]) ?? DateTime.Now;
                            var ast = _service.AddUserAsync(item, role);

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

        [HttpPost("seed-admin")]
        [AllowAnonymous]
        public async Task<IActionResult> SeedAdmin()
        {
            try
            {
                var existing = await _applicationDbContext.tbl_Users
                    .FirstOrDefaultAsync(x => x.UserName == "secureadmin");

                if (existing != null)
                {
                    return Ok("Already exists");
                }

                var user = new tbl_User
                {
                    Name = "Jatin",
                    Email = "jatinpankaj54.js@gmail.com",
                    Mobile = "9999999999",
                    UserName = "secureadmin",
                    Password = "Admin@123",
                    Role = "MASTER",
                    Status = true
                };

                var result = await _service.SeedUserAsync(user, "MASTER");

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}