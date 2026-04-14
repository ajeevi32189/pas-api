//using Ajeevi.IoT.Smart_Pole.Services.Interfaces;
//using System.Text;

//namespace Ajeevi.IoT.Smart_Pole.Services
//{
//    public class CaptchaService : ICaptchaService
//    {
//        private const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";

//        public string GenerateCaptcha()
//        {
//            var random = new Random();
//            var captcha = new StringBuilder();

//            for (int i = 0; i < 6; i++)
//            {
//                captcha.Append(chars[random.Next(chars.Length)]);
//            }

//            return captcha.ToString();
//        }

//        public bool ValidateCaptcha(string userCaptcha, string storedCaptcha)
//        {
//            if (string.IsNullOrEmpty(userCaptcha) || string.IsNullOrEmpty(storedCaptcha))
//                return false;

//            return userCaptcha == storedCaptcha;
//        }
//    }
//}

using Ajeevi.IoT.Smart_Pole.Services.Interfaces;
using Microsoft.Extensions.Caching.Memory;
using System.Text;

namespace Ajeevi.IoT.Smart_Pole.Services
{
    public class CaptchaService : ICaptchaService
    {
        private readonly IMemoryCache _cache;
        private const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghjkmnpqrstuvwxyz23456789";
        // ☝️ removed confusing chars like 0,O,1,l,I

        public CaptchaService(IMemoryCache cache)
        {
            _cache = cache;
        }

        public (string captchaId, string captchaText) GenerateCaptcha()
        {
            var random = new Random();
            var captchaText = new StringBuilder();

            for (int i = 0; i < 6; i++)
                captchaText.Append(chars[random.Next(chars.Length)]);

            // Generate unique ID for this captcha
            string captchaId = Guid.NewGuid().ToString();

            // Store in memory cache — expires in 5 minutes
            _cache.Set(
                $"captcha_{captchaId}",
                captchaText.ToString(),
                TimeSpan.FromMinutes(5)
            );

            return (captchaId, captchaText.ToString());
        }

        public bool ValidateCaptcha(string captchaId, string userInput)
        {
            if (string.IsNullOrEmpty(captchaId) || string.IsNullOrEmpty(userInput))
                return false;

            string cacheKey = $"captcha_{captchaId}";

            if (_cache.TryGetValue(cacheKey, out string storedCaptcha))
            {
                _cache.Remove(cacheKey); // ✅ one-time use, delete after validate
                return string.Equals(storedCaptcha, userInput, StringComparison.OrdinalIgnoreCase);
            }

            return false; // expired or not found
        }
    }
}