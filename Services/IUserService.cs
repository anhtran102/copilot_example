using ExampleApp.Models;

namespace ExampleApp.Services;

public interface IUserService
{
    Task<User?> GetByUsernameAsync(string username);
    Task<User?> GetByEmailAsync(string email);
    Task<User?> CreateUserAsync(string username, string password, string email);
    Task<bool> ValidateUserAsync(string username, string password);
    Task<bool> UpdateLastLoginAsync(int userId);
}
