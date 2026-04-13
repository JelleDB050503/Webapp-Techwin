using JoRPA.Blazor.Models;
using JoRPA.Blazor.Services.Interfaces;

namespace JoRPA.Blazor.Services;

/// <summary>
/// Configuratieservice voor applicatiegegevens
/// MIGRATION STATUS: Transitioning to backend OData endpoints
///
/// Current approach:
/// - Provides fallback hardcoded data for development/testing
/// - Should be replaced with UserService and ArticleService calls in production
/// - Backend implementation of /OData/Users and /OData/Articles endpoints required
/// </summary>
public sealed class ConfigurationService
{
    private readonly IUserService? _userService;
    private readonly IArticleService? _articleService;

    /// <summary>
    /// Lokale gebruikers fallback data (voor development/testing)
    /// In production, use UserService.GetAllAsync() instead
    ///
    /// ADMIN USER FOR TESTING - PIN VERIFICATION ENABLED
    /// User: Admin
    /// PIN: 1234
    /// </summary>
    private static readonly IReadOnlyList<User> Users =
    [
        new() { Id = "0", Name = "Admin", Initials = "AD", HashedPin = "03ac674216f3e15c761ee1a5e255f067953623c8b388b4459e13f978d7c846f4", HasSetupPin = true, Roles = ["Installer", "Team Leader", "Backoffice", "Admin"] }
    ];

    /// <summary>
    /// Lokale artikelen fallback data (voor development/testing)
    /// In production, use ArticleService.GetAllAsync() instead
    /// </summary>
    private static readonly IReadOnlyList<Article> Articles =
    [
        new() { Code = "SIL-001", Name = "Silicone kit white", Unit = "pcs", Price = 4.95m },
        new() { Code = "SIL-002", Name = "Silicone kit gray", Unit = "pcs", Price = 4.95m },
        new() { Code = "SCR-M6", Name = "Mounting screws M6 (box)", Unit = "box", Price = 8.50m },
        new() { Code = "FOAM-001", Name = "Expanding foam", Unit = "pcs", Price = 7.20m }
    ];

    public ConfigurationService(IUserService? userService = null, IArticleService? articleService = null)
    {
        _userService = userService;
        _articleService = articleService;
    }

    /// <summary>
    /// Geeft gebruikers voor login
    /// Tries backend first via UserService, falls back to hardcoded data if unavailable
    /// Backend authenticatie gebeurt via /api/User/LogOn endpoint
    /// </summary>
    public async Task<IReadOnlyList<User>> GetUsersAsync()
    {
        try
        {
            if (_userService != null)
            {
                var backendUsers = await _userService.GetAllAsync();
                if (backendUsers?.Count > 0)
                {
                    return backendUsers.AsReadOnly();
                }
            }
        }
        catch
        {
            // Fallback to hardcoded data if backend is unavailable
        }

        // Fallback: Return hardcoded data
        await Task.Delay(100);
        return Users;
    }

    /// <summary>
    /// Geeft beschikbare artikelen voor materiaaltoevoeging
    /// Tries backend first via ArticleService, falls back to hardcoded data if unavailable
    /// </summary>
    public async Task<IReadOnlyList<Article>> GetArticlesAsync()
    {
        try
        {
            if (_articleService != null)
            {
                var backendArticles = await _articleService.GetAllAsync();
                if (backendArticles?.Count > 0)
                {
                    return backendArticles.AsReadOnly();
                }
            }
        }
        catch
        {
            // Fallback to hardcoded data if backend is unavailable
        }

        // Fallback: Return hardcoded data
        await Task.Delay(100);
        return Articles;
    }
}





