using Ajeevi.IoT.Smart_Pole.DTOs;
using Ajeevi.IoT.Smart_Pole.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Ajeevi.IoT.Smart_Pole.Controllers
{
    [Route("api/profiles")]
    [ApiController, Authorize]
    public class ProfileController : ControllerBase
    {
        private readonly IProfileService _profileService;
        public ProfileController(IProfileService profileService)
        {
            _profileService = profileService;
        }

        [HttpPut("{id:long}")]
        public async Task<IActionResult> UpdateProfile(long id, [FromBody] Tbl_UserDto profile)
        {
            var updatedProfile = await _profileService.UpdateProfile(profile, id);
            if (updatedProfile == null)
            {
                return NotFound();
            }
            return Ok(updatedProfile);
        }
    }
}
