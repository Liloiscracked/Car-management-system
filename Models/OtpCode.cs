namespace CarDealership.Models
{
    public class OtpCode
    {
        public int Id { get; set; }
        
        public string Email { get; set; } = string.Empty;
        
        public string Code { get; set; } = string.Empty;
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public DateTime ExpiresAt { get; set; }
        
        public bool IsUsed { get; set; } = false;
        
        public string Action { get; set; } = string.Empty; // Login, Register, Purchase, UpdateVehicle
    }
}
