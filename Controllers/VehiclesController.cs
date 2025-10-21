using CarDealership.Data;
using CarDealership.DTOs;
using CarDealership.Models;
using CarDealership.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CarDealership.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VehiclesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IOtpService _otpService;
        private readonly ILogger<VehiclesController> _logger;

        public VehiclesController(
            ApplicationDbContext context,
            IOtpService otpService,
            ILogger<VehiclesController> logger)
        {
            _context = context;
            _otpService = otpService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetVehicles([FromQuery] VehicleFilterDto filter)
        {
            try
            {
                var query = _context.Vehicles.AsQueryable();

                // Apply filters
                if (!string.IsNullOrEmpty(filter.Make))
                    query = query.Where(v => v.Make.Contains(filter.Make));
                
                if (!string.IsNullOrEmpty(filter.Model))
                    query = query.Where(v => v.Model.Contains(filter.Model));
                
                if (filter.MinYear.HasValue)
                    query = query.Where(v => v.Year >= filter.MinYear.Value);
                
                if (filter.MaxYear.HasValue)
                    query = query.Where(v => v.Year <= filter.MaxYear.Value);
                
                if (filter.MinPrice.HasValue)
                    query = query.Where(v => v.Price >= filter.MinPrice.Value);
                
                if (filter.MaxPrice.HasValue)
                    query = query.Where(v => v.Price <= filter.MaxPrice.Value);
                
                if (!string.IsNullOrEmpty(filter.FuelType))
                    query = query.Where(v => v.FuelType == filter.FuelType);
                
                if (!string.IsNullOrEmpty(filter.Transmission))
                    query = query.Where(v => v.Transmission == filter.Transmission);
                
                if (!string.IsNullOrEmpty(filter.Color))
                    query = query.Where(v => v.Color.Contains(filter.Color));
                
                if (filter.IsAvailable.HasValue)
                    query = query.Where(v => v.IsAvailable == filter.IsAvailable.Value);

                // Get total count
                var totalCount = await query.CountAsync();

                // Apply pagination
                var vehicles = await query
                    .OrderByDescending(v => v.CreatedAt)
                    .Skip((filter.Page - 1) * filter.PageSize)
                    .Take(filter.PageSize)
                    .Select(v => new VehicleResponseDto
                    {
                        Id = v.Id,
                        Make = v.Make,
                        Model = v.Model,
                        Year = v.Year,
                        Color = v.Color,
                        Price = v.Price,
                        Mileage = v.Mileage,
                        FuelType = v.FuelType,
                        Transmission = v.Transmission,
                        Description = v.Description,
                        ImageUrl = v.ImageUrl,
                        IsAvailable = v.IsAvailable,
                        CreatedAt = v.CreatedAt,
                        UpdatedAt = v.UpdatedAt
                    })
                    .ToListAsync();

                return Ok(new
                {
                    vehicles,
                    totalCount,
                    page = filter.Page,
                    pageSize = filter.PageSize,
                    totalPages = (int)Math.Ceiling((double)totalCount / filter.PageSize)
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving vehicles");
                return StatusCode(500, new { message = "An error occurred while retrieving vehicles" });
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetVehicle(int id)
        {
            try
            {
                var vehicle = await _context.Vehicles
                    .FirstOrDefaultAsync(v => v.Id == id);

                if (vehicle == null)
                {
                    return NotFound(new { message = "Vehicle not found" });
                }

                var response = new VehicleResponseDto
                {
                    Id = vehicle.Id,
                    Make = vehicle.Make,
                    Model = vehicle.Model,
                    Year = vehicle.Year,
                    Color = vehicle.Color,
                    Price = vehicle.Price,
                    Mileage = vehicle.Mileage,
                    FuelType = vehicle.FuelType,
                    Transmission = vehicle.Transmission,
                    Description = vehicle.Description,
                    ImageUrl = vehicle.ImageUrl,
                    IsAvailable = vehicle.IsAvailable,
                    CreatedAt = vehicle.CreatedAt,
                    UpdatedAt = vehicle.UpdatedAt
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving vehicle {VehicleId}", id);
                return StatusCode(500, new { message = "An error occurred while retrieving the vehicle" });
            }
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateVehicle([FromBody] CreateVehicleDto createDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var vehicle = new Vehicle
                {
                    Make = createDto.Make,
                    Model = createDto.Model,
                    Year = createDto.Year,
                    Color = createDto.Color,
                    Price = createDto.Price,
                    Mileage = createDto.Mileage,
                    FuelType = createDto.FuelType,
                    Transmission = createDto.Transmission,
                    Description = createDto.Description,
                    ImageUrl = createDto.ImageUrl,
                    IsAvailable = true,
                    CreatedAt = DateTime.UtcNow
                };

                _context.Vehicles.Add(vehicle);
                await _context.SaveChangesAsync();

                var response = new VehicleResponseDto
                {
                    Id = vehicle.Id,
                    Make = vehicle.Make,
                    Model = vehicle.Model,
                    Year = vehicle.Year,
                    Color = vehicle.Color,
                    Price = vehicle.Price,
                    Mileage = vehicle.Mileage,
                    FuelType = vehicle.FuelType,
                    Transmission = vehicle.Transmission,
                    Description = vehicle.Description,
                    ImageUrl = vehicle.ImageUrl,
                    IsAvailable = vehicle.IsAvailable,
                    CreatedAt = vehicle.CreatedAt,
                    UpdatedAt = vehicle.UpdatedAt
                };

                _logger.LogInformation($"Vehicle created: {vehicle.Make} {vehicle.Model} by admin");
                return CreatedAtAction(nameof(GetVehicle), new { id = vehicle.Id }, response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating vehicle");
                return StatusCode(500, new { message = "An error occurred while creating the vehicle" });
            }
        }

        [HttpPost("request-update-otp")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> RequestUpdateOtp([FromQuery] int vehicleId)
        {
            try
            {
                var vehicle = await _context.Vehicles.FindAsync(vehicleId);
                if (vehicle == null)
                {
                    return NotFound(new { message = "Vehicle not found" });
                }

                var userEmail = User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value;
                if (string.IsNullOrEmpty(userEmail))
                {
                    return BadRequest(new { message = "User email not found" });
                }

                var otpCode = await _otpService.GenerateOtpAsync(userEmail, "UpdateVehicle");

                return Ok(new { message = "OTP sent successfully. Please check your console for the OTP code." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error requesting update OTP for vehicle {VehicleId}", vehicleId);
                return StatusCode(500, new { message = "An error occurred while processing your request" });
            }
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateVehicle(int id, [FromBody] UpdateVehicleDto updateDto, [FromQuery] string otpCode)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                if (string.IsNullOrEmpty(otpCode))
                {
                    return BadRequest(new { message = "OTP code is required for vehicle updates" });
                }

                var userEmail = User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value;
                if (string.IsNullOrEmpty(userEmail))
                {
                    return BadRequest(new { message = "User email not found" });
                }

                // Validate OTP
                var isValidOtp = await _otpService.ValidateOtpAsync(userEmail, otpCode, "UpdateVehicle");
                if (!isValidOtp)
                {
                    return BadRequest(new { message = "Invalid or expired OTP" });
                }

                var vehicle = await _context.Vehicles.FindAsync(id);
                if (vehicle == null)
                {
                    return NotFound(new { message = "Vehicle not found" });
                }

                // Update fields if provided
                if (!string.IsNullOrEmpty(updateDto.Make))
                    vehicle.Make = updateDto.Make;
                
                if (!string.IsNullOrEmpty(updateDto.Model))
                    vehicle.Model = updateDto.Model;
                
                if (updateDto.Year.HasValue)
                    vehicle.Year = updateDto.Year.Value;
                
                if (!string.IsNullOrEmpty(updateDto.Color))
                    vehicle.Color = updateDto.Color;
                
                if (updateDto.Price.HasValue)
                    vehicle.Price = updateDto.Price.Value;
                
                if (updateDto.Mileage.HasValue)
                    vehicle.Mileage = updateDto.Mileage.Value;
                
                if (!string.IsNullOrEmpty(updateDto.FuelType))
                    vehicle.FuelType = updateDto.FuelType;
                
                if (!string.IsNullOrEmpty(updateDto.Transmission))
                    vehicle.Transmission = updateDto.Transmission;
                
                if (updateDto.Description != null)
                    vehicle.Description = updateDto.Description;
                
                if (updateDto.ImageUrl != null)
                    vehicle.ImageUrl = updateDto.ImageUrl;
                
                if (updateDto.IsAvailable.HasValue)
                    vehicle.IsAvailable = updateDto.IsAvailable.Value;

                vehicle.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                var response = new VehicleResponseDto
                {
                    Id = vehicle.Id,
                    Make = vehicle.Make,
                    Model = vehicle.Model,
                    Year = vehicle.Year,
                    Color = vehicle.Color,
                    Price = vehicle.Price,
                    Mileage = vehicle.Mileage,
                    FuelType = vehicle.FuelType,
                    Transmission = vehicle.Transmission,
                    Description = vehicle.Description,
                    ImageUrl = vehicle.ImageUrl,
                    IsAvailable = vehicle.IsAvailable,
                    CreatedAt = vehicle.CreatedAt,
                    UpdatedAt = vehicle.UpdatedAt
                };

                _logger.LogInformation($"Vehicle {id} updated by admin");
                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating vehicle {VehicleId}", id);
                return StatusCode(500, new { message = "An error occurred while updating the vehicle" });
            }
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteVehicle(int id)
        {
            try
            {
                var vehicle = await _context.Vehicles.FindAsync(id);
                if (vehicle == null)
                {
                    return NotFound(new { message = "Vehicle not found" });
                }

                // Check if vehicle has any purchases
                var hasPurchases = await _context.Purchases.AnyAsync(p => p.VehicleId == id);
                if (hasPurchases)
                {
                    return BadRequest(new { message = "Cannot delete vehicle with existing purchases" });
                }

                _context.Vehicles.Remove(vehicle);
                await _context.SaveChangesAsync();

                _logger.LogInformation($"Vehicle {id} deleted by admin");
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting vehicle {VehicleId}", id);
                return StatusCode(500, new { message = "An error occurred while deleting the vehicle" });
            }
        }
    }
}
