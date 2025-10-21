using CarDealership.Data;
using CarDealership.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CarDealership.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class AdminController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<AdminController> _logger;

        public AdminController(ApplicationDbContext context, ILogger<AdminController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet("customers")]
        public async Task<IActionResult> GetAllCustomers()
        {
            try
            {
                var customers = await _context.Users
                    .Where(u => u.Role == "Customer")
                    .OrderBy(u => u.LastName)
                    .ThenBy(u => u.FirstName)
                    .Select(u => new UserResponseDto
                    {
                        Id = u.Id,
                        Email = u.Email,
                        FirstName = u.FirstName,
                        LastName = u.LastName,
                        Role = u.Role,
                        CreatedAt = u.CreatedAt,
                        LastLoginAt = u.LastLoginAt
                    })
                    .ToListAsync();

                return Ok(customers);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving customers");
                return StatusCode(500, new { message = "An error occurred while retrieving customers" });
            }
        }

        [HttpGet("customers/{id}")]
        public async Task<IActionResult> GetCustomer(int id)
        {
            try
            {
                var customer = await _context.Users
                    .Where(u => u.Id == id && u.Role == "Customer")
                    .Select(u => new UserResponseDto
                    {
                        Id = u.Id,
                        Email = u.Email,
                        FirstName = u.FirstName,
                        LastName = u.LastName,
                        Role = u.Role,
                        CreatedAt = u.CreatedAt,
                        LastLoginAt = u.LastLoginAt
                    })
                    .FirstOrDefaultAsync();

                if (customer == null)
                {
                    return NotFound(new { message = "Customer not found" });
                }

                return Ok(customer);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving customer {CustomerId}", id);
                return StatusCode(500, new { message = "An error occurred while retrieving the customer" });
            }
        }

        [HttpGet("customers/{id}/purchases")]
        public async Task<IActionResult> GetCustomerPurchases(int id)
        {
            try
            {
                var customer = await _context.Users
                    .FirstOrDefaultAsync(u => u.Id == id && u.Role == "Customer");

                if (customer == null)
                {
                    return NotFound(new { message = "Customer not found" });
                }

                var purchases = await _context.Purchases
                    .Where(p => p.UserId == id)
                    .Include(p => p.Vehicle)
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
                            Id = customer.Id,
                            Email = customer.Email,
                            FirstName = customer.FirstName,
                            LastName = customer.LastName,
                            Role = customer.Role,
                            CreatedAt = customer.CreatedAt,
                            LastLoginAt = customer.LastLoginAt
                        }
                    })
                    .ToListAsync();

                return Ok(purchases);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving purchases for customer {CustomerId}", id);
                return StatusCode(500, new { message = "An error occurred while retrieving customer purchases" });
            }
        }

        [HttpGet("statistics")]
        public async Task<IActionResult> GetStatistics()
        {
            try
            {
                var totalCustomers = await _context.Users.CountAsync(u => u.Role == "Customer");
                var totalVehicles = await _context.Vehicles.CountAsync();
                var availableVehicles = await _context.Vehicles.CountAsync(v => v.IsAvailable);
                var totalPurchases = await _context.Purchases.CountAsync();
                var pendingPurchases = await _context.Purchases.CountAsync(p => p.Status == "Pending");
                var completedPurchases = await _context.Purchases.CountAsync(p => p.Status == "Completed");
                var totalRevenue = await _context.Purchases
                    .Where(p => p.Status == "Completed")
                    .SumAsync(p => p.Price);

                var statistics = new
                {
                    TotalCustomers = totalCustomers,
                    TotalVehicles = totalVehicles,
                    AvailableVehicles = availableVehicles,
                    TotalPurchases = totalPurchases,
                    PendingPurchases = pendingPurchases,
                    CompletedPurchases = completedPurchases,
                    TotalRevenue = totalRevenue
                };

                return Ok(statistics);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving statistics");
                return StatusCode(500, new { message = "An error occurred while retrieving statistics" });
            }
        }
    }
}
