using Ajeevi.IoT.Smart_Pole.Data;
using Ajeevi.IoT.Smart_Pole.DTOs;
using Ajeevi.IoT.Smart_Pole.Helpers;
using Ajeevi.IoT.Smart_Pole.Models;
using Ajeevi.IoT.Smart_Pole.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Ajeevi.IoT.Smart_Pole.Services
{
    public class UserService : IUserService
    {
        private readonly IConfiguration _config;
        private readonly ApplicationDBContext _applicationDBContext;
        private readonly IHttpContextAccessor _HttpContextAccessor;

        public UserService(IConfiguration config, ApplicationDBContext applicationDBContext, IHttpContextAccessor httpContextAccessor)
        {
            _config = config;
            _applicationDBContext = applicationDBContext;
            _HttpContextAccessor = httpContextAccessor;
        }

        public string SaveMedia(IFormFile file)
        {
            if (file == null || file.Length == 0)
                throw new Exception("No file uploaded");

            var extension = Path.GetExtension(file.FileName).ToLower();

            // 🔐 Allowed Image Extensions
            var imageExtensions = new[] { ".jpg", ".jpeg", ".png" };

            // 🔐 Allowed Video Extensions
            var videoExtensions = new[] { ".mp4", ".avi", ".mov", ".mkv", ".mp3" };

            // 🔐 Check allowed types
            if (!imageExtensions.Contains(extension) && !videoExtensions.Contains(extension))
                throw new Exception("Invalid file type");

            // 🔐 MIME Types
            var imageMimeTypes = new[] { "image/jpeg", "image/png" };
            var videoMimeTypes = new[] { "video/mp4", "video/x-msvideo", "video/quicktime", "video/x-matroska", "audio/mpeg" };

            var contentType = file.ContentType.ToLower();

            if (!imageMimeTypes.Contains(contentType) && !videoMimeTypes.Contains(contentType))
                throw new Exception("Invalid file content type");

            // 🔐 File Size Check
            if (imageExtensions.Contains(extension))
            {
                // 5MB for image
                if (file.Length > 5 * 1024 * 1024)
                    throw new Exception("Image size exceeded (Max 5MB)");
            }
            else if (videoExtensions.Contains(extension))
            {
                // 100MB for video
                if (file.Length > 100 * 1024 * 1024)
                    throw new Exception("Video size exceeded (Max 100MB)");
            }

            // 🔐 File name validation
            if (file.FileName.Contains("..") || file.FileName.Contains("%00"))
                throw new Exception("Invalid file name");

            // 🔐 Folder selection
            string folder = imageExtensions.Contains(extension) ? "images" : "audios";

            var uploadFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", folder);

            if (!Directory.Exists(uploadFolder))
                Directory.CreateDirectory(uploadFolder);

            // 🔐 Generate safe filename
            var fileName = $"{Guid.NewGuid()}{extension}";
            var filePath = Path.Combine(uploadFolder, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                file.CopyTo(stream);
            }

            return $"/uploads/{folder}/{fileName}";
        }

        public async Task<tbl_User> AddUserAsync(tbl_User user, string role)
        {
            if (role != "MASTER" && role != "ADMIN")
                throw new UnauthorizedAccessException();

            // ✅ SANITIZE INPUT
            user = Tools.Sanitize(user);

            // ✅ VALIDATION (Accept Known Good)
            if (!Tools.IsValidString(user.Name))
                throw new Exception("Invalid Name");

            if (!Tools.IsValidEmail(user.Email))
                throw new Exception("Invalid Email");

            if (!Tools.IsValidMobile(user.Mobile))
                throw new Exception("Invalid Mobile Number");

            if (!Tools.IsValidString(user.UserName))
                throw new Exception("Invalid Username");

            // 🔐 Password Policy
            if (!Tools.IsStrongPassword(user.Password))
                throw new Exception("Password must be strong");

            if (user.Password.ToLower().Contains(user.UserName.ToLower()))
                throw new Exception("Password should not contain username");

            List<string> commonPasswords = new()
            {
                "Password@123", "123456", "admin123"
            };

            if (commonPasswords.Contains(user.Password))
                throw new Exception("Common password not allowed");

            var salt = Tools.GenerateSalt();
            var hashedPassword = Tools.HashPassword(user.Password, salt);

            var newUser = new tbl_User
            {
                Id = Tools.GenerateId(),
                Name = user.Name,
                Email = user.Email,
                Mobile = user.Mobile,
                UserName = user.UserName,
                Password = hashedPassword,
                Salt = salt,
                FailedAttempts = 0,
                LockoutEnd = null,
                Role = user.Role,
                Status = true,
                RegDate = DateTime.Now
            };

            await _applicationDBContext.tbl_Users.AddAsync(newUser);
            await _applicationDBContext.SaveChangesAsync();

            var history = new UserPasswordHistory
            {
                Id = Tools.GenerateId(),
                UserId = newUser.Id,
                PasswordHash = newUser.Password,
                CreatedAt = DateTime.Now
            };

            await _applicationDBContext.UserPasswordHistories.AddAsync(history);
            await _applicationDBContext.SaveChangesAsync();

            return newUser;
        }

        public async Task<tbl_User> UpdateUserAsync(tbl_User user, string role)
        {
            var existingUser = await _applicationDBContext.tbl_Users.FindAsync(user.Id);

            if (existingUser == null)
                throw new Exception("User not found");

            if (role != "MASTER" && role != "ADMIN")
                throw new UnauthorizedAccessException();

            // ✅ SANITIZE
            user = Tools.Sanitize(user);

            // ✅ VALIDATION
            if (!Tools.IsValidString(user.Name))
                throw new Exception("Invalid Name");

            if (!Tools.IsValidEmail(user.Email))
                throw new Exception("Invalid Email");

            if (!Tools.IsValidMobile(user.Mobile))
                throw new Exception("Invalid Mobile Number");

            if (!Tools.IsValidString(user.UserName))
                throw new Exception("Invalid Username");

            existingUser.Name = user.Name;
            existingUser.Email = user.Email;
            existingUser.Mobile = user.Mobile;
            existingUser.UserName = user.UserName;

            if (!string.IsNullOrEmpty(user.Password))
            {
                // 🔐 Password Policy
                if (!Tools.IsStrongPassword(user.Password))
                    throw new Exception("Password must be strong");

                if (user.Password.ToLower().Contains(existingUser.UserName.ToLower()))
                    throw new Exception("Password should not contain username");

                List<string> commonPasswords = new()
    {
        "Password@123", "123456", "admin123"
    };

                if (commonPasswords.Contains(user.Password))
                    throw new Exception("Common password not allowed");

                // Get last 5 passwords
                var lastPasswords = await _applicationDBContext.UserPasswordHistories
                    .Where(x => x.UserId == existingUser.Id)
                    .OrderByDescending(x => x.CreatedAt)
                    .Take(5)
                    .ToListAsync();

                foreach (var old in lastPasswords)
                {
                    var hashedNew = Tools.HashPassword(user.Password, existingUser.Salt);

                    if (hashedNew == old.PasswordHash)
                        throw new Exception("Cannot reuse last 5 passwords");
                }

                // New password save
                var salt = Tools.GenerateSalt();
                var newHash = Tools.HashPassword(user.Password, salt);

                existingUser.Password = newHash;
                existingUser.Salt = salt;

                // Save history
                var history = new UserPasswordHistory
                {
                    Id = Tools.GenerateId(),
                    UserId = existingUser.Id,
                    PasswordHash = newHash,
                    CreatedAt = DateTime.Now
                };

                await _applicationDBContext.UserPasswordHistories.AddAsync(history);
            }

            existingUser.Role = user.Role;
            existingUser.Status = user.Status;

            await _applicationDBContext.SaveChangesAsync();

            return existingUser;
        }

        public async Task<UserLoginResponseDTO> LoginAsync(string username, string password)
        {
            var httpContext = _HttpContextAccessor.HttpContext;

            var ipAddress = httpContext?.Connection?.RemoteIpAddress?.ToString();
            var userAgent = httpContext?.Request?.Headers["User-Agent"].ToString();

            var user = await _applicationDBContext.tbl_Users
                .FirstOrDefaultAsync(x => x.UserName == username && x.Status == true);

            // ❌ USER NOT FOUND
            if (user == null)
            {
                WriteLog.WriteLogs($"Login failed for {username} from IP {ipAddress}");
                return null;
            }

            // 🔒 LOCK CHECK
            if (user.LockoutEnd != null && user.LockoutEnd > DateTime.Now)
            {
                WriteLog.WriteLogs($"Account locked attempt: {username} from IP {ipAddress}");
                return null;
            }

            var hashed = Tools.HashPassword(password, user.Salt);

            // ❌ WRONG PASSWORD
            if (user.Password != hashed)
            {
                user.FailedAttempts++;

                if (user.FailedAttempts >= 3)
                    user.LockoutEnd = DateTime.Now.AddMinutes(15);

                await _applicationDBContext.SaveChangesAsync();

                WriteLog.WriteLogs($"Invalid password for {username} from IP {ipAddress}");
                return null;
            }

            // ✅ SUCCESS
            user.FailedAttempts = 0;
            user.LockoutEnd = null;

            await _applicationDBContext.SaveChangesAsync();

            WriteLog.WriteLogs($"Login success: {username} from IP {ipAddress}");

            var claims = new List<Claim>
    {
        new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
        new Claim(ClaimTypes.Role, user.Role),
        new Claim(ClaimTypes.Name, user.UserName),
        new Claim(ClaimTypes.Email, user.Email)
    };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_config["JwtSettings:SecretKey"])
            );

            var token = new JwtSecurityToken(
                issuer: _config["JwtSettings:Issuer"],
                audience: _config["JwtSettings:Audience"],
                claims: claims,
                expires: DateTime.Now.AddHours(1),
                signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
            );

            return new UserLoginResponseDTO
            {
                Token = new JwtSecurityTokenHandler().WriteToken(token),
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                Mobile = user.Mobile,
                UserName = user.UserName,
                Role = user.Role
            };
        }

        public async Task<List<tbl_User>> GetAllUserAsync(string role, long userId)
        {
            return await _applicationDBContext.tbl_Users.Where(x => x.Status).ToListAsync();
        }

        public async Task<tbl_User> GetUserByIdAsync(long id, string role, long userId)
        {
            return await _applicationDBContext.tbl_Users.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<tbl_User> DeleteUserAsync(long id, string role)
        {
            var user = await _applicationDBContext.tbl_Users.FindAsync(id);
            user.Status = false;
            await _applicationDBContext.SaveChangesAsync();
            return user;
        }

        public dynamic ExportData(string role, long userId)
        {
            return _applicationDBContext.tbl_Users.ToList();
        }

        public int ImportData(List<tbl_User> data)
        {
            _applicationDBContext.tbl_Users.AddRange(data);
            _applicationDBContext.SaveChanges();
            return data.Count;
        }
        public async Task<tbl_User> SeedUserAsync(tbl_User user, string role)
        {
            try
            {
                if (role != "ADMIN" && role != "MASTER")
                {
                    throw new UnauthorizedAccessException("");
                }

                // 🔐 Password Policy
                if (!Tools.IsStrongPassword(user.Password))
                    throw new Exception("Password must be strong (8 chars, upper, lower, number, special)");

                if (user.Password.ToLower().Contains(user.UserName.ToLower()))
                    throw new Exception("Password should not contain username");

                List<string> commonPasswords = new()
                {
                    "Password@123", "123456", "admin123"
                };

                if (commonPasswords.Contains(user.Password))
                    throw new Exception("Common password not allowed");

                var salt = Tools.GenerateSalt();

                var newUser = new tbl_User
                {
                    Id = Tools.GenerateId(),
                    Name = user.Name,
                    Email = user.Email,
                    Mobile = user.Mobile,
                    UserName = user.UserName,
                    Password = Tools.HashPassword(user.Password, salt),
                    Salt = salt,
                    Role = user.Role,
                    Status = true,
                    RegDate = DateTime.Now
                };

                await _applicationDBContext.tbl_Users.AddAsync(newUser);
                await _applicationDBContext.SaveChangesAsync();

                return newUser;
            }
            catch (Exception ex)
            {
                throw new Exception("Error adding user: " + ex.ToString());
            }
        }

        public async Task<tbl_User> GetUserByUsernameAsync(string username)
        {
            return await _applicationDBContext.tbl_Users
                .FirstOrDefaultAsync(x => x.UserName == username && x.Status == true);
        }

        public async Task<bool> ResetPasswordAsync(string username, string newPassword)
        {
            var user = await _applicationDBContext.tbl_Users
                .FirstOrDefaultAsync(x => x.UserName == username && x.Status == true);

            if (user == null)
                return false;

            // 🔐 same password block
            var oldHash = Tools.HashPassword(newPassword, user.Salt);
            if (oldHash == user.Password)
                throw new Exception("You cannot reuse old password");

            var newSalt = Tools.GenerateSalt();
            var newHash = Tools.HashPassword(newPassword, newSalt);

            user.Password = newHash;
            user.Salt = newSalt;

            await _applicationDBContext.SaveChangesAsync();

            return true;
        }
    }
}