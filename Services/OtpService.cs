using CarDealership.Data;
using CarDealership.Models;
using Microsoft.EntityFrameworkCore;

namespace CarDealership.Services
{
    public class OtpService : IOtpService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<OtpService> _logger;
        private const int OTP_LENGTH = 6;
        private const int OTP_EXPIRY_MINUTES = 6000;

        public OtpService(ApplicationDbContext context, ILogger<OtpService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<string> GenerateOtpAsync(string email, string action)
        {
            // Clean up expired OTPs first
            await CleanupExpiredOtpsAsync();

            // Invalidate any existing OTPs for this email and action
            var existingOtps = await _context.OtpCodes
                .Where(o => o.Email == email && o.Action == action && !o.IsUsed)
                .ToListAsync();

            foreach (var existingOtp in existingOtps)
            {
                existingOtp.IsUsed = true;
            }

            // Generate new OTP
            var otpCode = GenerateRandomCode(OTP_LENGTH);
            var expiresAt = DateTime.UtcNow.AddMinutes(OTP_EXPIRY_MINUTES);

            var otp = new OtpCode
            {
                Email = email,
                Code = otpCode,
                Action = action,
                CreatedAt = DateTime.UtcNow,
                ExpiresAt = expiresAt,
                IsUsed = false
            };

            _context.OtpCodes.Add(otp);
            await _context.SaveChangesAsync();

            // Simulate OTP delivery (console output)
            _logger.LogInformation($"OTP for {action} sent to {email}: {otpCode} (Expires at: {expiresAt:yyyy-MM-dd HH:mm:ss} UTC)");
            Console.WriteLine($"\n=== OTP NOTIFICATION ===");
            Console.WriteLine($"Email: {email}");
            Console.WriteLine($"Action: {action}");
            Console.WriteLine($"OTP Code: {otpCode}");
            Console.WriteLine($"Expires: {expiresAt:yyyy-MM-dd HH:mm:ss} UTC");
            Console.WriteLine($"========================\n");

            return otpCode;
        }

        public async Task<bool> ValidateOtpAsync(string email, string code, string action)
        {
            var otp = await _context.OtpCodes
                .FirstOrDefaultAsync(o => o.Email == email && 
                                         o.Code == code && 
                                         o.Action == action && 
                                         !o.IsUsed && 
                                         o.ExpiresAt > DateTime.UtcNow);

            if (otp == null)
            {
                _logger.LogWarning($"Invalid OTP attempt for {email} with action {action}");
                return false;
            }

            // Mark OTP as used
            otp.IsUsed = true;
            await _context.SaveChangesAsync();

            _logger.LogInformation($"OTP validated successfully for {email} with action {action}");
            return true;
        }

        public async Task CleanupExpiredOtpsAsync()
        {
            var expiredOtps = await _context.OtpCodes
                .Where(o => o.ExpiresAt <= DateTime.UtcNow)
                .ToListAsync();

            if (expiredOtps.Any())
            {
                _context.OtpCodes.RemoveRange(expiredOtps);
                await _context.SaveChangesAsync();
                _logger.LogInformation($"Cleaned up {expiredOtps.Count} expired OTPs");
            }
        }

        private string GenerateRandomCode(int length)
        {
            const string chars = "0123456789";
            var random = new Random();
            return new string(Enumerable.Repeat(chars, length)
                .Select(s => s[random.Next(s.Length)]).ToArray());
        }
    }
}
