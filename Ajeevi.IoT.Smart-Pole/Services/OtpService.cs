using Ajeevi.IoT.Smart_Pole.Services.Interfaces;
using System.Collections.Concurrent;

public class OtpService : IOtpService
{
    private static ConcurrentDictionary<string, (string otp, DateTime expiry)> _otpStore
        = new ConcurrentDictionary<string, (string, DateTime)>();

    private readonly IEmailService _emailService;

    public OtpService(IEmailService emailService)
    {
        _emailService = emailService;
    }

    public async Task<string> GenerateOtpAsync(string username, string email)
    {
        var otp = new Random().Next(100000, 999999).ToString();

        _otpStore[username] = (otp, DateTime.Now.AddMinutes(5));

        await _emailService.SendEmailAsync(
            email,
            "Password Reset OTP",
            $"Your OTP for VMD Portal is <b>{otp}</b>. It will expire in 5 minutes."
        );

        return otp;
    }

    public Task<bool> VerifyOtpAsync(string username, string otp)
    {
        if (_otpStore.TryGetValue(username, out var stored))
        {
            if (stored.otp == otp && stored.expiry > DateTime.Now)
            {
                _otpStore.TryRemove(username, out _);
                return Task.FromResult(true);
            }
        }

        return Task.FromResult(false);
    }
}