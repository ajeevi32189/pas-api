using Ajeevi.IoT.Smart_Pole.Data;
using Ajeevi.IoT.Smart_Pole.DTOs;
using Ajeevi.IoT.Smart_Pole.Models;
using Ajeevi.IoT.Smart_Pole.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajeevi.IoT.Smart_Pole.Services
{
    public class ProfileService : IProfileService
    {
        private readonly ApplicationDBContext _applicationDBContext;

        public ProfileService(ApplicationDBContext applicationDBContext)
        {
            _applicationDBContext = applicationDBContext;
        }

        public async Task<string> UpdateProfile(Tbl_UserDto user, long userId)
        {
            try
            {
                var existingUser = _applicationDBContext.tbl_Users.FirstOrDefault(u => u.Id == userId);
                if (existingUser != null)
                {
                    existingUser.Name = user.Name;
                    existingUser.Email = user.Email;
                    existingUser.Mobile = user.Mobile;
                    existingUser.UserName = user.UserName;
                    if (!string.IsNullOrEmpty(user.Password))
                    {
                        existingUser.Password = user.Password;
                    }
                    await _applicationDBContext.SaveChangesAsync();
                    return "Profile updated successfully.";
                }
                else
                {
                    return "User not found.";
                }
            }
            catch (Exception ex)
            {
                return $"An error occurred: {ex.Message}";
            }
        }
    }
}
