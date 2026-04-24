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
        new() { Id = "0", Name = "Admin", Initials = "AD", HashedPin = "03ac674216f3e15c761ee1a5e255f067953623c8b388b4459e13f978d7c846f4", HasSetupPin = true, Roles = ["Installer", "Team Leader", "Backoffice", "Admin"] },
        new() { Id = "1", Name = "Jan Jansen", Initials = "JJ", HashedPin = "03ac674216f3e15c761ee1a5e255f067953623c8b388b4459e13f978d7c846f4", HasSetupPin = true, Roles = ["Installer", "Team Leader"] },
        new() { Id = "2", Name = "Maria Garcia", Initials = "MG", HashedPin = "03ac674216f3e15c761ee1a5e255f067953623c8b388b4459e13f978d7c846f4", HasSetupPin = true, Roles = ["Installer"] },
        new() { Id = "3", Name = "Peter van den Berg", Initials = "PB", HashedPin = "03ac674216f3e15c761ee1a5e255f067953623c8b388b4459e13f978d7c846f4", HasSetupPin = true, Roles = ["Team Leader", "Backoffice"] },
        new() { Id = "4", Name = "Anna Schmidt", Initials = "AS", HashedPin = "03ac674216f3e15c761ee1a5e255f067953623c8b388b4459e13f978d7c846f4", HasSetupPin = true, Roles = ["Installer", "Team Leader"] },
        new() { Id = "5", Name = "Robert Wijsman", Initials = "RW", HashedPin = "03ac674216f3e15c761ee1a5e255f067953623c8b388b4459e13f978d7c846f4", HasSetupPin = true, Roles = ["Backoffice"] },
        new() { Id = "6", Name = "Sophia van Keulen", Initials = "SK", HashedPin = "03ac674216f3e15c761ee1a5e255f067953623c8b388b4459e13f978d7c846f4", HasSetupPin = true, Roles = ["Installer"] }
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
        new() { Code = "FOAM-001", Name = "Expanding foam", Unit = "pcs", Price = 7.20m },
        new() { Code = "GLASS-001", Name = "Glass pane 1000x800mm", Unit = "pcs", Price = 125.50m },
        new() { Code = "FRAME-001", Name = "Aluminium frame profile", Unit = "meter", Price = 18.75m },
        new() { Code = "HINGE-001", Name = "Stainless steel hinge", Unit = "pcs", Price = 35.00m },
        new() { Code = "HANDLE-001", Name = "Brass window handle", Unit = "pcs", Price = 18.95m },
        new() { Code = "GASKET-001", Name = "Rubber gasket tape 10mm", Unit = "meter", Price = 2.50m },
        new() { Code = "PANEL-001", Name = "Mounting plate RVS", Unit = "pcs", Price = 28.75m },
        new() { Code = "LOCK-001", Name = "Window lock mechanism", Unit = "pcs", Price = 45.00m },
        new() { Code = "SEAL-001", Name = "Weather seal strip", Unit = "meter", Price = 3.20m }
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





