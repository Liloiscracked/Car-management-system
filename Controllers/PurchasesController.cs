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
    [Authorize]
    public class PurchasesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IOtpService _otpService;
        private readonly ILogger<PurchasesController> _logger;

        public PurchasesController(
            ApplicationDbContext context,
            IOtpService otpService,
            ILogger<PurchasesController> logger)
        {
            _context = context;
            _otpService = otpService;
            _logger = logger;
        }

        [HttpPost("request-purchase-otp")]
        public async Task<IActionResult> RequestPurchaseOtp([FromBody] CreatePurchaseRequestDto requestDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                // Check if vehicle exists and is available
                var vehicle = await _context.Vehicles.FindAsync(requestDto.VehicleId);
                if (vehicle == null)
                {
                    return NotFound(new { message = "Vehicle not found" });
                }

                if (!vehicle.IsAvailable)
                {
                    return BadRequest(new { message = "Vehicle is not available for purchase" });
                }

                var userEmail = User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value;
                if (string.IsNullOrEmpty(userEmail))
                {
                    return BadRequest(new { message = "User email not found" });
                }

                var otpCode = await _otpService.GenerateOtpAsync(userEmail, "Purchase");

                return Ok(new { message = "OTP sent successfully. Please check your console for the OTP code." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error requesting purchase OTP");
                return StatusCode(500, new { message = "An error occurred while processing your request" });
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreatePurchaseRequest([FromBody] CreatePurchaseRequestDto requestDto, [FromQuery] string otpCode)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                if (string.IsNullOrEmpty(otpCode))
                {
                    return BadRequest(new { message = "OTP code is required for purchase requests" });
                }

                var userEmail = User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value;
                if (string.IsNullOrEmpty(userEmail))
                {
                    return BadRequest(new { message = "User email not found" });
                }

                // Validate OTP
                var isValidOtp = await _otpService.ValidateOtpAsync(userEmail, otpCode, "Purchase");
                if (!isValidOtp)
                {
                    return BadRequest(new { message = "Invalid or expired OTP" });
                }

                // Get user ID
                var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "0");

                // Check if vehicle exists and is available
                var vehicle = await _context.Vehicles.FindAsync(requestDto.VehicleId);
                if (vehicle == null)
                {
                    return NotFound(new { message = "Vehicle not found" });
                }

                if (!vehicle.IsAvailable)
                {
                    return BadRequest(new { message = "Vehicle is not available for purchase" });
                }

                // Check if user already has a pending purchase for this vehicle
                var existingPurchase = await _context.Purchases
                    .FirstOrDefaultAsync(p => p.UserId == userId && p.VehicleId == requestDto.VehicleId && p.Status == "Pending");

                if (existingPurchase != null)
                {
                    return BadRequest(new { message = "You already have a pending purchase request for this vehicle" });
                }

                // Create purchase request
                var purchase = new Purchase
                {
                    UserId = userId,
                    VehicleId = requestDto.VehicleId,
                    Price = vehicle.Price,
                    Status = "Pending",
                    CreatedAt = DateTime.UtcNow,
                    Notes = requestDto.Notes
                };

                _context.Purchases.Add(purchase);
                await _context.SaveChangesAsync();

                // Load related data for response
                await _context.Entry(purchase)
                    .Reference(p => p.Vehicle)
                    .LoadAsync();

                await _context.Entry(purchase)
                    .Reference(p => p.User)
                    .LoadAsync();

                var response = new PurchaseResponseDto
                {
                    Id = purchase.Id,
                    UserId = purchase.UserId,
                    VehicleId = purchase.VehicleId,
                    Price = purchase.Price,
                    Status = purchase.Status,
                    CreatedAt = purchase.CreatedAt,
                    CompletedAt = purchase.CompletedAt,
                    Notes = purchase.Notes,
                    Vehicle = new VehicleResponseDto
                    {
                        Id = purchase.Vehicle.Id,
                        Make = purchase.Vehicle.Make,
                        Model = purchase.Vehicle.Model,
                        Year = purchase.Vehicle.Year,
                        Color = purchase.Vehicle.Color,
                        Price = purchase.Vehicle.Price,
                        Mileage = purchase.Vehicle.Mileage,
                        FuelType = purchase.Vehicle.FuelType,
                        Transmission = purchase.Vehicle.Transmission,
                        Description = purchase.Vehicle.Description,
                        ImageUrl = purchase.Vehicle.ImageUrl,
                        IsAvailable = purchase.Vehicle.IsAvailable,
                        CreatedAt = purchase.Vehicle.CreatedAt,
                        UpdatedAt = purchase.Vehicle.UpdatedAt
                    },
                    User = new UserResponseDto
                    {
                        Id = purchase.User.Id,
                        Email = purchase.User.Email,
                        FirstName = purchase.User.FirstName,
                        LastName = purchase.User.LastName,
                        Role = purchase.User.Role,
                        CreatedAt = purchase.User.CreatedAt,
                        LastLoginAt = purchase.User.LastLoginAt
                    }
                };

                _logger.LogInformation($"Purchase request created by user {userId} for vehicle {requestDto.VehicleId}");
                return CreatedAtAction(nameof(GetPurchase), new { id = purchase.Id }, response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating purchase request");
                return StatusCode(500, new { message = "An error occurred while creating the purchase request" });
            }
        }

        [HttpGet("my-purchases")]
        public async Task<IActionResult> GetMyPurchases()
        {
            try
            {
                var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "0");

                var purchases = await _context.Purchases
                    .Where(p => p.UserId == userId)
                    .Include(p => p.Vehicle)
                    .Include(p => p.User)
                    .OrderByDescending(p => p.CreatedAt)
                    .Select(p => new PurchaseResponseDto
                    {
                        Id = p.Id,
                        UserId = p.UserId,
                        VehicleId = p.VehicleId,
                        Price = p.Price,
                        Status = p.Status,
                        CreatedAt = p.CreatedAt,
                        CompletedAt = p.CompletedAt,
                        Notes = p.Notes,
                        Vehicle = new VehicleResponseDto
                        {
                            Id = p.Vehicle.Id,
                            Make = p.Vehicle.Make,
                            Model = p.Vehicle.Model,
                            Year = p.Vehicle.Year,
                            Color = p.Vehicle.Color,
                            Price = p.Vehicle.Price,
                            Mileage = p.Vehicle.Mileage,
                            FuelType = p.Vehicle.FuelType,
                            Transmission = p.Vehicle.Transmission,
                            Description = p.Vehicle.Description,
                            ImageUrl = p.Vehicle.ImageUrl,
                            IsAvailable = p.Vehicle.IsAvailable,
                            CreatedAt = p.Vehicle.CreatedAt,
                            UpdatedAt = p.Vehicle.UpdatedAt
                        },
                        User = new UserResponseDto
                        {
                            Id = p.User.Id,
                            Email = p.User.Email,
                            FirstName = p.User.FirstName,
                            LastName = p.User.LastName,
                            Role = p.User.Role,
                            CreatedAt = p.User.CreatedAt,
                            LastLoginAt = p.User.LastLoginAt
                        }
                    })
                    .ToListAsync();

                return Ok(purchases);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving user purchases");
                return StatusCode(500, new { message = "An error occurred while retrieving your purchases" });
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetPurchase(int id)
        {
            try
            {
                var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "0");
                var userRole = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;

                var purchase = await _context.Purchases
                    .Include(p => p.Vehicle)
                    .Include(p => p.User)
                    .FirstOrDefaultAsync(p => p.Id == id);

                if (purchase == null)
                {
                    return NotFound(new { message = "Purchase not found" });
                }

                // Users can only view their own purchases, admins can view all
                if (userRole != "Admin" && purchase.UserId != userId)
                {
                    return Forbid();
                }

                var response = new PurchaseResponseDto
                {
                    Id = purchase.Id,
                    UserId = purchase.UserId,
                    VehicleId = purchase.VehicleId,
                    Price = purchase.Price,
                    Status = purchase.Status,
                    CreatedAt = purchase.CreatedAt,
                    CompletedAt = purchase.CompletedAt,
                    Notes = purchase.Notes,
                    Vehicle = new VehicleResponseDto
                    {
                        Id = purchase.Vehicle.Id,
                        Make = purchase.Vehicle.Make,
                        Model = purchase.Vehicle.Model,
                        Year = purchase.Vehicle.Year,
                        Color = purchase.Vehicle.Color,
                        Price = purchase.Vehicle.Price,
                        Mileage = purchase.Vehicle.Mileage,
                        FuelType = purchase.Vehicle.FuelType,
                        Transmission = purchase.Vehicle.Transmission,
                        Description = purchase.Vehicle.Description,
                        ImageUrl = purchase.Vehicle.ImageUrl,
                        IsAvailable = purchase.Vehicle.IsAvailable,
                        CreatedAt = purchase.Vehicle.CreatedAt,
                        UpdatedAt = purchase.Vehicle.UpdatedAt
                    },
                    User = new UserResponseDto
                    {
                        Id = purchase.User.Id,
                        Email = purchase.User.Email,
                        FirstName = purchase.User.FirstName,
                        LastName = purchase.User.LastName,
                        Role = purchase.User.Role,
                        CreatedAt = purchase.User.CreatedAt,
                        LastLoginAt = purchase.User.LastLoginAt
                    }
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving purchase {PurchaseId}", id);
                return StatusCode(500, new { message = "An error occurred while retrieving the purchase" });
            }
        }

        [HttpGet("all")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAllPurchases()
        {
            try
            {
                var purchases = await _context.Purchases
                    .Include(p => p.Vehicle)
                    .Include(p => p.User)
                    .OrderByDescending(p => p.CreatedAt)
                    .Select(p => new PurchaseResponseDto
                    {
                        Id = p.Id,
                        UserId = p.UserId,
                        VehicleId = p.VehicleId,
                        Price = p.Price,
                        Status = p.Status,
                        CreatedAt = p.CreatedAt,
                        CompletedAt = p.CompletedAt,
                        Notes = p.Notes,
                        Vehicle = new VehicleResponseDto
                        {
                            Id = p.Vehicle.Id,
                            Make = p.Vehicle.Make,
                            Model = p.Vehicle.Model,
                            Year = p.Vehicle.Year,
                            Color = p.Vehicle.Color,
                            Price = p.Vehicle.Price,
                            Mileage = p.Vehicle.Mileage,
                            FuelType = p.Vehicle.FuelType,
                            Transmission = p.Vehicle.Transmission,
                            Description = p.Vehicle.Description,
                            ImageUrl = p.Vehicle.ImageUrl,
                            IsAvailable = p.Vehicle.IsAvailable,
                            CreatedAt = p.Vehicle.CreatedAt,
                            UpdatedAt = p.Vehicle.UpdatedAt
                        },
                        User = new UserResponseDto
                        {
                            Id = p.User.Id,
                            Email = p.User.Email,
                            FirstName = p.User.FirstName,
                            LastName = p.User.LastName,
                            Role = p.User.Role,
                            CreatedAt = p.User.CreatedAt,
                            LastLoginAt = p.User.LastLoginAt
                        }
                    })
                    .ToListAsync();

                return Ok(purchases);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving all purchases");
                return StatusCode(500, new { message = "An error occurred while retrieving purchases" });
            }
        }

        [HttpPut("{id}/status")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdatePurchaseStatus(int id, [FromBody] UpdatePurchaseStatusDto statusDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var purchase = await _context.Purchases
                    .Include(p => p.Vehicle)
                    .FirstOrDefaultAsync(p => p.Id == id);

                if (purchase == null)
                {
                    return NotFound(new { message = "Purchase not found" });
                }

                purchase.Status = statusDto.Status;
                if (!string.IsNullOrEmpty(statusDto.Notes))
                {
                    purchase.Notes = statusDto.Notes;
                }

                if (statusDto.Status == "Completed")
                {
                    purchase.CompletedAt = DateTime.UtcNow;
                    purchase.Vehicle.IsAvailable = false;
                }

                await _context.SaveChangesAsync();

                _logger.LogInformation($"Purchase {id} status updated to {statusDto.Status} by admin");
                return Ok(new { message = "Purchase status updated successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating purchase status for purchase {PurchaseId}", id);
                return StatusCode(500, new { message = "An error occurred while updating the purchase status" });
            }
        }
    }
}
