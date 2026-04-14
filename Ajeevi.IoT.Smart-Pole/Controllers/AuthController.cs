//using Ajeevi.IoT.Smart_Pole.DTOs;
//using Ajeevi.IoT.Smart_Pole.Services;
//using Ajeevi.IoT.Smart_Pole.Services.Interfaces;
//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.AspNetCore.RateLimiting;

//namespace Ajeevi.IoT.Smart_Pole.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class AuthController : ControllerBase
//    {
//        private readonly IUserService _userService;
//        private readonly ICaptchaService _captchaService;
//        private readonly TokenService _tokenService;
//        private readonly IOtpService _otpService;

//        public AuthController(IUserService userService, ICaptchaService captchaService, TokenService tokenService, IOtpService otpService)
//        {
//            _userService = userService;
//            _captchaService = captchaService;
//            _tokenService = tokenService;
//            _otpService = otpService;
//        }

//        // ✅ STEP 1: GET CAPTCHA
//        [AllowAnonymous]
//        [HttpGet("captcha")]
//        public IActionResult GetCaptcha()
//        {
//            var captcha = _captchaService.GenerateCaptcha();

//            HttpContext.Session.SetString("captcha", captcha);

//            return Ok(new ApiResponse<object>
//            {
//                Success = true,
//                Message = "Captcha generated",
//                Data = new { captcha }
//            });
//        }

//        // ✅ STEP 2: LOGIN WITH CAPTCHA
//        [AllowAnonymous]
//        [EnableRateLimiting("loginPolicy")]
//        [HttpPost("login")]
//        public async Task<IActionResult> LoginAuth(
//            [FromForm] string username,
//            [FromForm] string password,
//            [FromForm] string captcha)
//        {
//            try
//            {
//                var storedCaptcha = HttpContext.Session.GetString("captcha");

//                if (!_captchaService.ValidateCaptcha(captcha, storedCaptcha))
//                {
//                    return Unauthorized(new ApiResponse<object>
//                    {
//                        Success = false,
//                        Message = "Invalid captcha"
//                    });
//                }

//                var result = await _userService.LoginAsync(username, password);

//                if (result == null)
//                {
//                    return Unauthorized(new ApiResponse<object>
//                    {
//                        Success = false,
//                        Message = "Invalid username or password"
//                    });
//                }

//                return Ok(new ApiResponse<object>
//                {
//                    Success = true,
//                    Message = "Login successful",
//                    Data = result
//                });
//            }
//            catch
//            {
//                return StatusCode(500, new ApiResponse<object>
//                {
//                    Success = false,
//                    Message = "Something went wrong"
//                });
//            }
//        }

//        // ✅ FILE UPLOAD
//        [HttpPost("file")]
//        public IActionResult ImageUpload(IFormFile formFile)
//        {
//            try
//            {
//                var result = _userService.SaveImage(formFile);

//                return Ok(new ApiResponse<object>
//                {
//                    Success = true,
//                    Message = "File uploaded successfully",
//                    Data = new { filePath = result }
//                });
//            }
//            catch
//            {
//                return BadRequest(new ApiResponse<object>
//                {
//                    Success = false,
//                    Message = "Invalid file upload"
//                });
//            }
//        }

//        // ✅ LOGOUT
//        [Authorize]
//        [HttpPost("logout")]
//        public async Task<IActionResult> Logout()
//        {
//            try
//            {
//                var token = HttpContext.Request.Headers["Authorization"]
//                                .ToString()
//                                .Replace("Bearer ", "");

//                await _tokenService.RevokeToken(token);

//                return Ok(new ApiResponse<object>
//                {
//                    Success = true,
//                    Message = "Logged out successfully"
//                });
//            }
//            catch
//            {
//                return StatusCode(500, new ApiResponse<object>
//                {
//                    Success = false,
//                    Message = "Something went wrong"
//                });
//            }
//        }

//        [AllowAnonymous]
//        [HttpPost("forgot-password")]
//        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequestDto model)
//        {
//            if (string.IsNullOrEmpty(model.Username))
//                return BadRequest("Username required");

//            var user = await _userService.GetUserByUsernameAsync(model.Username);

//            if (user == null)
//                return BadRequest("User not found");

//            await _otpService.GenerateOtpAsync(user.UserName, user.Email);

//            HttpContext.Session.SetString("ResetUser", user.UserName);

//            return Ok(new ApiResponse<object>
//            {
//                Success = true,
//                Message = "OTP sent to registered email"
//            });
//        }

//        [AllowAnonymous]
//        [HttpPost("reset-password")]
//        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDto model)
//        {
//            var sessionUser = HttpContext.Session.GetString("ResetUser");

//            if (sessionUser != model.Username)
//                return BadRequest("Session expired");

//            if (!Tools.IsStrongPassword(model.NewPassword))
//                return BadRequest("Weak password");

//            var validOtp = await _otpService.VerifyOtpAsync(model.Username, model.Otp);

//            if (!validOtp)
//                return BadRequest("Invalid OTP");

//            var result = await _userService.ResetPasswordAsync(model.Username, model.NewPassword);

//            if (!result)
//                return BadRequest("Reset failed");

//            HttpContext.Session.Remove("ResetUser");

//            return Ok(new ApiResponse<object>
//            {
//                Success = true,
//                Message = "Password reset successful"
//            });
//        }
//    }
//}

using Ajeevi.IoT.Smart_Pole.DTOs;
using Ajeevi.IoT.Smart_Pole.Services;
using Ajeevi.IoT.Smart_Pole.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Caching.Memory;

namespace Ajeevi.IoT.Smart_Pole.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly ICaptchaService _captchaService;
        private readonly TokenService _tokenService;
        private readonly IOtpService _otpService;
        private readonly IMemoryCache _cache; // ✅ ADD THIS

        public AuthController(
            IUserService userService,
            ICaptchaService captchaService,
            TokenService tokenService,
            IOtpService otpService,
            IMemoryCache cache) // ✅ ADD THIS
        {
            _userService = userService;
            _captchaService = captchaService;
            _tokenService = tokenService;
            _otpService = otpService;
            _cache = cache; // ✅ ADD THIS
        }

        // ✅ STEP 1: GET CAPTCHA
        [AllowAnonymous]
        [HttpGet("captcha")]
        public IActionResult GetCaptcha()
        {
            var (captchaId, captchaText) = _captchaService.GenerateCaptcha();

            // ❌ REMOVED: HttpContext.Session.SetString("captcha", captcha);
            // ✅ captcha is now stored in IMemoryCache inside CaptchaService

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Captcha generated",
                Data = new
                {
                    captchaId,      // ✅ send this to frontend
                    captcha = captchaText
                }
            });
        }

        // ✅ STEP 2: LOGIN WITH CAPTCHA
        [AllowAnonymous]
        [EnableRateLimiting("loginPolicy")]
        [HttpPost("login")]
        public async Task<IActionResult> LoginAuth(
            [FromForm] string username,
            [FromForm] string password,
            [FromForm] string captcha,
            [FromForm] string captchaId) // ✅ ADD THIS PARAMETER
        {
            try
            {
                // ❌ REMOVED: var storedCaptcha = HttpContext.Session.GetString("captcha");
                // ✅ ValidateCaptcha now uses captchaId to look up from cache

                if (!_captchaService.ValidateCaptcha(captchaId, captcha))
                {
                    return Unauthorized(new ApiResponse<object>
                    {
                        Success = false,
                        Message = "Invalid captcha"
                    });
                }

                var result = await _userService.LoginAsync(username, password);

                if (result == null)
                {
                    return Unauthorized(new ApiResponse<object>
                    {
                        Success = false,
                        Message = "Invalid username or password"
                    });
                }

                return Ok(new ApiResponse<object>
                {
                    Success = true,
                    Message = "Login successful",
                    Data = result
                });
            }
            catch
            {
                return StatusCode(500, new ApiResponse<object>
                {
                    Success = false,
                    Message = "Something went wrong"
                });
            }
        }

        // ✅ FILE UPLOAD — NO CHANGES
        [HttpPost("file")]
        public IActionResult ImageUpload(IFormFile formFile)
        {
            try
            {
                //var result = _userService.SaveImage(formFile);
                var result = _userService.SaveMedia(formFile);
                return Ok(new ApiResponse<object>
                {
                    Success = true,
                    Message = "File uploaded successfully",
                    Data = new { filePath = result }
                });
            }
            catch
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Invalid file upload"
                });
            }
        }

        // ✅ LOGOUT — NO CHANGES
        [Authorize]
        [HttpPost("logout")]
        public async Task<IActionResult> Logout()
        {
            try
            {
                var token = HttpContext.Request.Headers["Authorization"]
                    .ToString()
                    .Replace("Bearer ", "");

                await _tokenService.RevokeToken(token);

                return Ok(new ApiResponse<object>
                {
                    Success = true,
                    Message = "Logged out successfully"
                });
            }
            catch
            {
                return StatusCode(500, new ApiResponse<object>
                {
                    Success = false,
                    Message = "Something went wrong"
                });
            }
        }

        // ✅ FORGOT PASSWORD — replace Session with IMemoryCache
        [AllowAnonymous]
        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequestDto model)
        {
            if (string.IsNullOrEmpty(model.Username))
                return BadRequest("Username required");

            var user = await _userService.GetUserByUsernameAsync(model.Username);

            if (user == null)
                return BadRequest("User not found");

            await _otpService.GenerateOtpAsync(user.UserName, user.Email);

            // ❌ REMOVED: HttpContext.Session.SetString("ResetUser", user.UserName);
            // ✅ Store in cache with 10 min expiry
            string resetKey = $"reset_{user.UserName}";
            _cache.Set(resetKey, user.UserName, TimeSpan.FromMinutes(10));

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "OTP sent to registered email"
            });
        }

        // ✅ RESET PASSWORD — replace Session with IMemoryCache
        [AllowAnonymous]
        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDto model)
        {
            // ❌ REMOVED: var sessionUser = HttpContext.Session.GetString("ResetUser");
            // ✅ Read from cache
            string resetKey = $"reset_{model.Username}";

            if (!_cache.TryGetValue(resetKey, out string cachedUser)
                || cachedUser != model.Username)
                return BadRequest("Session expired");

            if (!Tools.IsStrongPassword(model.NewPassword))
                return BadRequest("Weak password");

            var validOtp = await _otpService.VerifyOtpAsync(model.Username, model.Otp);

            if (!validOtp)
                return BadRequest("Invalid OTP");

            var result = await _userService.ResetPasswordAsync(model.Username, model.NewPassword);

            if (!result)
                return BadRequest("Reset failed");

            // ❌ REMOVED: HttpContext.Session.Remove("ResetUser");
            // ✅ Remove from cache
            _cache.Remove(resetKey);

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Password reset successful"
            });
        }
    }
}