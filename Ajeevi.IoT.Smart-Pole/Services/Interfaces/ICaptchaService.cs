//namespace Ajeevi.IoT.Smart_Pole.Services.Interfaces
//{
//    public interface ICaptchaService
//    {
//        string GenerateCaptcha();
//        bool ValidateCaptcha(string userCaptcha, string storedCaptcha);
//    }
//}

namespace Ajeevi.IoT.Smart_Pole.Services.Interfaces
{
    public interface ICaptchaService
    {
        (string captchaId, string captchaText) GenerateCaptcha();
        bool ValidateCaptcha(string captchaId, string userInput);
    }
}