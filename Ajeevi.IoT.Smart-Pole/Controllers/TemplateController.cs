using Ajeevi.IoT.Smart_Pole.Data;
using Ajeevi.IoT.Smart_Pole.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Ajeevi.IoT.Smart_Pole.Controllers
{
    [Route("api/templates")]
    [ApiController, Authorize]
    public class TemplateController : ControllerBase
    {
        private readonly ApplicationDBContext _context;
        public TemplateController(ApplicationDBContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetTemplates()
        {
            try
            {
                var templates = await _context.tbl_Templates.ToListAsync();
                if (templates == null || templates.Count == 0)
                {
                    return Ok("No available templates.");
                }
                return Ok(templates);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error retrieving data: {ex.Message}");
            }
        }

        [HttpGet("{id:long}")]
        public async Task<IActionResult> GetTemplateById(long id)
        {
            try
            {
                var template = await _context.tbl_Templates.FindAsync(id);
                if (template == null)
                {
                    return NotFound($"Template with ID {id} not found.");
                }
                return Ok(template);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error retrieving data: {ex.Message}");
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateTemplate([FromBody] tbl_Template template)
        {
            try
            {
                var role = User.FindFirst(ClaimTypes.Role)?.Value;
                if (role != "MASTER" && role != "ADMIN")
                {
                    return Forbid("You do not have permission to create templates.");
                }

                var newTemplate = new tbl_Template
                {
                    Id = Tools.GenerateId(),
                    Name = template.Name,
                    Contents = template.Contents,
                    Status = template.Status,
                    RegDate = DateTime.Now
                };
                _context.tbl_Templates.Add(newTemplate);
                await _context.SaveChangesAsync();
                return Ok(newTemplate);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error creating template: {ex.Message}");
            }
        }

        [HttpPut("{id:long}")]
        public async Task<IActionResult> UpdateTemplate(long id, [FromBody] tbl_Template template)
        {
            try
            {
                var role = User.FindFirst(ClaimTypes.Role)?.Value;
                if (role != "MASTER" && role != "ADMIN")
                {
                    return Forbid("You do not have permission to create templates.");
                }

                var existingTemplate = await _context.tbl_Templates.FindAsync(id);
                if (existingTemplate == null)
                {
                    return NotFound();
                }
                existingTemplate.Name = template.Name;
                existingTemplate.Contents = template.Contents;
                existingTemplate.Status = template.Status;
                _context.tbl_Templates.Update(existingTemplate);
                await _context.SaveChangesAsync();
                return Ok(existingTemplate);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error updating template: {ex.Message}");
            }
        }

        [HttpDelete("{id:long}")]
        public async Task<IActionResult> DeleteTemplate(long id)
        {
            try
            {
                var role = User.FindFirst(ClaimTypes.Role)?.Value;
                if (role != "MASTER" && role != "ADMIN")
                {
                    return Forbid("You do not have permission to create templates.");
                }

                var template = await _context.tbl_Templates.FindAsync(id);
                if (template == null)
                {
                    return NotFound();
                }
                _context.tbl_Templates.Remove(template);
                await _context.SaveChangesAsync();
                return Ok($"Template with Id {id} deleted successfully.");
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error deleting template: {ex.Message}");
            }
        }
    }
}
