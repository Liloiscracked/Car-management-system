using System.ComponentModel.DataAnnotations;

namespace CarDealership.Models
{
    public class Vehicle
    {
        public int Id { get; set; }
        
        [Required]
        public string Make { get; set; } = string.Empty;
        
        [Required]
        public string Model { get; set; } = string.Empty;
        
        [Required]
        public int Year { get; set; }
        
        [Required]
        public string Color { get; set; } = string.Empty;
        
        [Required]
        public decimal Price { get; set; }
        
        [Required]
        public int Mileage { get; set; }
        
        [Required]
        public string FuelType { get; set; } = string.Empty; // Gas, Electric, Hybrid
        
        [Required]
        public string Transmission { get; set; } = string.Empty; // Manual, Automatic
        
        public string? Description { get; set; }
        
        public string? ImageUrl { get; set; }
        
        public bool IsAvailable { get; set; } = true;
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public DateTime? UpdatedAt { get; set; }
        
        // Navigation properties
        public ICollection<Purchase> Purchases { get; set; } = new List<Purchase>();
    }
}
