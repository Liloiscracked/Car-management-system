using System.ComponentModel.DataAnnotations;

namespace CarDealership.Models
{
    public class Purchase
    {
        public int Id { get; set; }
        
        [Required]
        public int UserId { get; set; }
        
        [Required]
        public int VehicleId { get; set; }
        
        [Required]
        public decimal Price { get; set; }
        
        [Required]
        public string Status { get; set; } = "Pending"; // Pending, Approved, Completed, Cancelled
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public DateTime? CompletedAt { get; set; }
        
        public string? Notes { get; set; }
        
        // Navigation properties
        public User User { get; set; } = null!;
        public Vehicle Vehicle { get; set; } = null!;
    }
}
