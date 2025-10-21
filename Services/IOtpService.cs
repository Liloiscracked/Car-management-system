namespace CarDealership.Services
{
    public interface IOtpService
    {
        Task<string> GenerateOtpAsync(string email, string action);
        Task<bool> ValidateOtpAsync(string email, string code, string action);
        Task CleanupExpiredOtpsAsync();
    }
}
