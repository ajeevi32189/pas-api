namespace Ajeevi.IoT.Smart_Pole.Services.Interfaces
{
    public interface IOtpService
    {
        Task<string> GenerateOtpAsync(string username, string email);
        Task<bool> VerifyOtpAsync(string username, string otp);
    }
}
