using JoRPA.Blazor.Models;

namespace JoRPA.Blazor.Services;

/// <summary>
/// Configuratieservice voor applicatiegegevens
/// Backend bevat geen Users/Articles OData endpoints, dus gebruiken we lokale data
/// Dit is temporair tot backend deze endpoints implementeert
/// </summary>
public sealed class ConfigurationService
{
    /// <summary>
    /// Lokale gebruikers (backend heeft geen /OData/Users endpoint)
    /// TODO: Migreren naar backend OData endpoint als beschikbaar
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
    /// Lokale artikelen (backend heeft geen /OData/Articles endpoint)
    /// TODO: Migreren naar backend OData endpoint als beschikbaar
    /// </summary>
    private static readonly IReadOnlyList<Article> Articles =
    [
        new() { Code = "SIL-001", Name = "Silicone kit white", Unit = "pcs", Price = 4.95m },
        new() { Code = "SIL-002", Name = "Silicone kit gray", Unit = "pcs", Price = 4.95m },
        new() { Code = "SCR-M6", Name = "Mounting screws M6 (box)", Unit = "box", Price = 8.50m },
        new() { Code = "FOAM-001", Name = "Expanding foam", Unit = "pcs", Price = 7.20m }
    ];

    /// <summary>
    /// Geeft gebruikers voor login
    /// Backend authenticatie gebeurt via /api/User/LogOn endpoint
    /// </summary>
    public async Task<IReadOnlyList<User>> GetUsersAsync()
    {
        // Simulate async operation
        await Task.Delay(100);
        return Users;
    }

    /// <summary>
    /// Geeft beschikbare artikelen voor materiaaltoevoeging
    /// </summary>
    public async Task<IReadOnlyList<Article>> GetArticlesAsync()
    {
        // Simulate async operation
        await Task.Delay(100);
        return Articles;
    }
}





