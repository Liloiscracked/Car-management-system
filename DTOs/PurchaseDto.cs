using System.ComponentModel.DataAnnotations;

namespace CarDealership.DTOs
{
    public class CreatePurchaseRequestDto
    {
        [Required]
        public int VehicleId { get; set; }
        
        public string? Notes { get; set; }
    }

    public class UpdatePurchaseStatusDto
    {
        [Required]
        public string Status { get; set; } = string.Empty; // Pending, Approved, Completed, Cancelled
        
        public string? Notes { get; set; }
    }

    public class PurchaseResponseDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int VehicleId { get; set; }
        public decimal Price { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime? CompletedAt { get; set; }
        public string? Notes { get; set; }
        public VehicleResponseDto Vehicle { get; set; } = null!;
        public UserResponseDto User { get; set; } = null!;
    }
}
