using JoRPA.Blazor.Models;

namespace JoRPA.Blazor.Services.Interfaces;

/// <summary>
/// Interface for User Service - Enables mocking and testing
/// </summary>
public interface IUserService
{
    /// <summary>
    /// Get all users from backend
    /// </summary>
    Task<List<User>?> GetAllAsync();

    /// <summary>
    /// Get user by ID from backend
    /// </summary>
    Task<User?> GetByIdAsync(int id);

    /// <summary>
    /// Create new user in backend
    /// </summary>
    Task<User?> CreateAsync(User user);

    /// <summary>
    /// Update existing user in backend
    /// </summary>
    Task<User?> UpdateAsync(User user);

    /// <summary>
    /// Delete user by ID in backend
    /// </summary>
    Task DeleteAsync(int id);
}
