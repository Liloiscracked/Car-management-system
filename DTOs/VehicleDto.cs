using System.ComponentModel.DataAnnotations;

namespace CarDealership.DTOs
{
    public class CreateVehicleDto
    {
        [Required]
        public string Make { get; set; } = string.Empty;
        
        [Required]
        public string Model { get; set; } = string.Empty;
        
        [Required]
        [Range(1900, 2030)]
        public int Year { get; set; }
        
        [Required]
        public string Color { get; set; } = string.Empty;
        
        [Required]
        [Range(0, double.MaxValue)]
        public decimal Price { get; set; }
        
        [Required]
        [Range(0, int.MaxValue)]
        public int Mileage { get; set; }
        
        [Required]
        public string FuelType { get; set; } = string.Empty;
        
        [Required]
        public string Transmission { get; set; } = string.Empty;
        
        public string? Description { get; set; }
        
        public string? ImageUrl { get; set; }
    }

    public class UpdateVehicleDto
    {
        public string? Make { get; set; }
        public string? Model { get; set; }
        
        [Range(1900, 2030)]
        public int? Year { get; set; }
        
        public string? Color { get; set; }
        
        [Range(0, double.MaxValue)]
        public decimal? Price { get; set; }
        
        [Range(0, int.MaxValue)]
        public int? Mileage { get; set; }
        
        public string? FuelType { get; set; }
        public string? Transmission { get; set; }
        public string? Description { get; set; }
        public string? ImageUrl { get; set; }
        public bool? IsAvailable { get; set; }
    }

    public class VehicleResponseDto
    {
        public int Id { get; set; }
        public string Make { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public int Year { get; set; }
        public string Color { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Mileage { get; set; }
        public string FuelType { get; set; } = string.Empty;
        public string Transmission { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? ImageUrl { get; set; }
        public bool IsAvailable { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }

    public class VehicleFilterDto
    {
        public string? Make { get; set; }
        public string? Model { get; set; }
        public int? MinYear { get; set; }
        public int? MaxYear { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public string? FuelType { get; set; }
        public string? Transmission { get; set; }
        public string? Color { get; set; }
        public bool? IsAvailable { get; set; } = true;
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
