using Microsoft.EntityFrameworkCore;
using ExampleApp.Data;
using ExampleApp.Models;

namespace ExampleApp.Services;

public class UserService : IUserService
{
    private readonly AppDbContext _context;
    private readonly ILogger<UserService> _logger;

    public UserService(AppDbContext context, ILogger<UserService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<User?> GetByUsernameAsync(string username)
    {
        return await _context.Users
            .FirstOrDefaultAsync(u => u.Username == username && u.IsActive);
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        return await _context.Users
            .FirstOrDefaultAsync(u => u.Email == email && u.IsActive);
    }

    public async Task<User?> CreateUserAsync(string username, string password, string email)
    {
        try
        {
            // Check if username already exists
            var existingUser = await GetByUsernameAsync(username);
            if (existingUser != null)
            {
                _logger.LogWarning("Username {Username} already exists", username);
                return null;
            }

            // Check if email already exists
            var existingEmail = await GetByEmailAsync(email);
            if (existingEmail != null)
            {
                _logger.LogWarning("Email {Email} already exists", email);
                return null;
            }

            // Hash the password
            var passwordHash = BCrypt.Net.BCrypt.HashPassword(password);

            var user = new User
            {
                Username = username,
                PasswordHash = passwordHash,
                Email = email,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            _logger.LogInformation("User {Username} created successfully", username);
            return user;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating user {Username}", username);
            return null;
        }
    }

    public async Task<bool> ValidateUserAsync(string username, string password)
    {
        var user = await GetByUsernameAsync(username);
        if (user == null)
        {
            return false;
        }

        return BCrypt.Net.BCrypt.Verify(password, user.PasswordHash);
    }

    public async Task<bool> UpdateLastLoginAsync(int userId)
    {
        try
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
            {
                return false;
            }

            user.LastLoginAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating last login for user {UserId}", userId);
            return false;
        }
    }
}
