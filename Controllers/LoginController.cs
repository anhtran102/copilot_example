using Microsoft.AspNetCore.Mvc;
using ExampleApp.Services;

namespace ExampleApp.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LoginController : ControllerBase
{
    private readonly ILogger<LoginController> _logger;
    private readonly IUserService _userService;

    public LoginController(ILogger<LoginController> logger, IUserService userService)
    {
        _logger = logger;
        _userService = userService;
    }

    /// <summary>
    /// User login endpoint
    /// </summary>
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        if (string.IsNullOrEmpty(request.Username) || string.IsNullOrEmpty(request.Password))
        {
            return BadRequest(new { message = "Username and password are required" });
        }

        // Validate user credentials
        var isValid = await _userService.ValidateUserAsync(request.Username, request.Password);
        if (!isValid)
        {
            return Unauthorized(new { message = "Invalid username or password" });
        }

        var user = await _userService.GetByUsernameAsync(request.Username);
        if (user != null)
        {
            await _userService.UpdateLastLoginAsync(user.Id);
            
            var token = GenerateToken(request.Username);
            return Ok(new LoginResponse
            {
                Success = true,
                Token = token,
                Username = request.Username,
                Message = "Login successful"
            });
        }

        return Unauthorized(new { message = "Invalid username or password" });
    }

    /// <summary>
    /// User registration endpoint
    /// </summary>
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        if (string.IsNullOrEmpty(request.Username) || string.IsNullOrEmpty(request.Password))
        {
            return BadRequest(new { message = "Username and password are required" });
        }

        if (string.IsNullOrEmpty(request.Email))
        {
            return BadRequest(new { message = "Email is required" });
        }

        // Create user in database
        var user = await _userService.CreateUserAsync(request.Username, request.Password, request.Email);
        
        if (user == null)
        {
            return BadRequest(new { message = "Username or email already exists" });
        }

        _logger.LogInformation("User registered successfully: {Username}", request.Username);

        return Ok(new
        {
            success = true,
            message = "User registered successfully",
            username = user.Username,
            email = user.Email,
            createdAt = user.CreatedAt
        });
    }

    /// <summary>
    /// Logout endpoint
    /// </summary>
    [HttpPost("logout")]
    public IActionResult Logout()
    {
        // Sample logout logic (clear session/token)
        return Ok(new { message = "Logout successful" });
    }

    /// <summary>
    /// Get current user info
    /// </summary>
    [HttpGet("me")]
    public IActionResult GetCurrentUser()
    {
        // Sample - in real app, get user from token/session
        return Ok(new
        {
            username = "admin",
            email = "admin@example.com",
            role = "Administrator"
        });
    }

    /// <summary>
    /// Get user info by username
    /// </summary>
    [HttpGet("user/{username}")]
    public async Task<IActionResult> GetUserByUsername(string username)
    {
        if (string.IsNullOrEmpty(username))
        {
            return BadRequest(new { message = "Username is required" });
        }

        var user = await _userService.GetByUsernameAsync(username);
        
        if (user == null)
        {
            return NotFound(new { message = "User not found" });
        }

        return Ok(new
        {
            id = user.Id,
            username = user.Username,
            email = user.Email,
            createdAt = user.CreatedAt,
            lastLoginAt = user.LastLoginAt,
            isActive = user.IsActive
        });
    }

    /// <summary>
    /// Change password endpoint
    /// </summary>
    [HttpPost("change-password")]
    public IActionResult ChangePassword([FromBody] ChangePasswordRequest request)
    {
        if (string.IsNullOrEmpty(request.OldPassword) || string.IsNullOrEmpty(request.NewPassword))
        {
            return BadRequest(new { message = "Old password and new password are required" });
        }

        // Sample password change logic
        return Ok(new { message = "Password changed successfully" });
    }

    private string GenerateToken(string username)
    {
        // Sample token generation (use JWT or proper authentication in production)
        return Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes($"{username}:{DateTime.UtcNow.Ticks}"));
    }
}

// Request/Response models
public record LoginRequest(string Username, string Password);

public record LoginResponse
{
    public bool Success { get; init; }
    public string Token { get; init; } = string.Empty;
    public string Username { get; init; } = string.Empty;
    public string Message { get; init; } = string.Empty;
}

public record RegisterRequest(string Username, string Password, string Email);

public record ChangePasswordRequest(string OldPassword, string NewPassword);
