using CarDealership.Data;
using CarDealership.DTOs;
using CarDealership.Models;
using CarDealership.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CarDealership.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IOtpService _otpService;
        private readonly IJwtService _jwtService;
        private readonly ILogger<AuthController> _logger;

        public AuthController(
            ApplicationDbContext context,
            IOtpService otpService,
            IJwtService jwtService,
            ILogger<AuthController> logger)
        {
            _context = context;
            _otpService = otpService;
            _jwtService = jwtService;
            _logger = logger;
        }

        [HttpPost("request-otp")]
        public async Task<IActionResult> RequestOtp([FromBody] LoginDto loginDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                // Check if user exists
                var user = await _context.Users
                    .FirstOrDefaultAsync(u => u.Email == loginDto.Email);

                if (user == null)
                {
                    return BadRequest(new { message = "Invalid email or password" });
                }

                // Verify password
                if (!BCrypt.Net.BCrypt.Verify(loginDto.Password, user.PasswordHash))
                {
                    return BadRequest(new { message = "Invalid email or password" });
                }

                // Generate OTP
                var otpCode = await _otpService.GenerateOtpAsync(loginDto.Email, "Login");

                return Ok(new { message = "OTP sent successfully. Please check your console for the OTP code." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error requesting OTP for login");
                return StatusCode(500, new { message = "An error occurred while processing your request" });
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] OtpVerificationDto otpDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                // Validate OTP
                var isValidOtp = await _otpService.ValidateOtpAsync(otpDto.Email, otpDto.OtpCode, otpDto.Action);
                if (!isValidOtp)
                {
                    return BadRequest(new { message = "Invalid or expired OTP" });
                }

                // Get user
                var user = await _context.Users
                    .FirstOrDefaultAsync(u => u.Email == otpDto.Email);

                if (user == null)
                {
                    return BadRequest(new { message = "User not found" });
                }

                // Update last login
                user.LastLoginAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();

                // Generate JWT token
                var token = _jwtService.GenerateToken(user);
                var expiresAt = DateTime.UtcNow.AddMinutes(60);

                var response = new AuthResponseDto
                {
                    Token = token,
                    User = new UserResponseDto
                    {
                        Id = user.Id,
                        Email = user.Email,
                        FirstName = user.FirstName,
                        LastName = user.LastName,
                        Role = user.Role,
                        CreatedAt = user.CreatedAt,
                        LastLoginAt = user.LastLoginAt
                    },
                    ExpiresAt = expiresAt
                };

                _logger.LogInformation($"User {user.Email} logged in successfully");
                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during login");
                return StatusCode(500, new { message = "An error occurred while processing your request" });
            }
        }

        [HttpPost("request-registration-otp")]
        public async Task<IActionResult> RequestRegistrationOtp([FromBody] RegisterDto registerDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                // Check if user already exists
                var existingUser = await _context.Users
                    .FirstOrDefaultAsync(u => u.Email == registerDto.Email);

                if (existingUser != null)
                {
                    return BadRequest(new { message = "User with this email already exists" });
                }

                // Generate OTP for registration
                var otpCode = await _otpService.GenerateOtpAsync(registerDto.Email, "Register");

                return Ok(new { message = "OTP sent successfully. Please check your console for the OTP code." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error requesting registration OTP");
                return StatusCode(500, new { message = "An error occurred while processing your request" });
            }
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto registerDto, [FromQuery] string otpCode)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                if (string.IsNullOrEmpty(otpCode))
                {
                    return BadRequest(new { message = "OTP code is required" });
                }

                // Validate OTP
                var isValidOtp = await _otpService.ValidateOtpAsync(registerDto.Email, otpCode, "Register");
                if (!isValidOtp)
                {
                    return BadRequest(new { message = "Invalid or expired OTP" });
                }

                // Check if user already exists
                var existingUser = await _context.Users
                    .FirstOrDefaultAsync(u => u.Email == registerDto.Email);

                if (existingUser != null)
                {
                    return BadRequest(new { message = "User with this email already exists" });
                }

                // Create new user
                var user = new User
                {
                    Email = registerDto.Email,
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword(registerDto.Password),
                    FirstName = registerDto.FirstName,
                    LastName = registerDto.LastName,
                    Role = "Customer",
                    CreatedAt = DateTime.UtcNow
                };

                _context.Users.Add(user);
                await _context.SaveChangesAsync();

                // Generate JWT token
                var token = _jwtService.GenerateToken(user);
                var expiresAt = DateTime.UtcNow.AddMinutes(60);

                var response = new AuthResponseDto
                {
                    Token = token,
                    User = new UserResponseDto
                    {
                        Id = user.Id,
                        Email = user.Email,
                        FirstName = user.FirstName,
                        LastName = user.LastName,
                        Role = user.Role,
                        CreatedAt = user.CreatedAt,
                        LastLoginAt = user.LastLoginAt
                    },
                    ExpiresAt = expiresAt
                };

                _logger.LogInformation($"New user registered: {user.Email}");
                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during registration");
                return StatusCode(500, new { message = "An error occurred while processing your request" });
            }
        }
    }
}
