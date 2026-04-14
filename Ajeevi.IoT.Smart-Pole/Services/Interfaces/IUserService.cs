using Ajeevi.IoT.Smart_Pole.DTOs;
using Ajeevi.IoT.Smart_Pole.Models;

namespace Ajeevi.IoT.Smart_Pole.Services.Interfaces
{
    public interface IUserService
    {
        string SaveMedia(IFormFile file);
        Task<List<tbl_User>> GetAllUserAsync(string role, long userId);
        Task<tbl_User> GetUserByIdAsync(long id, string role, long userId);
        Task<tbl_User> AddUserAsync(tbl_User user, string role);
        Task<tbl_User> UpdateUserAsync(tbl_User user, string role);
        Task<tbl_User> DeleteUserAsync(long id, string role);
        Task<UserLoginResponseDTO> LoginAsync(string username, string password);
        Task<tbl_User> SeedUserAsync(tbl_User user, string role);
        Task<tbl_User> GetUserByUsernameAsync(string username);
        Task<bool> ResetPasswordAsync(string username, string newPassword);
        dynamic ExportData(string role, long userId);
        int ImportData(List<tbl_User> data);
    }
}