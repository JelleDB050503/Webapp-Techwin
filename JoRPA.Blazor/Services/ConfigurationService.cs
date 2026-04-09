using JoRPA.Blazor.Models;

namespace JoRPA.Blazor.Services;

/// <summary>
/// Configuratieservice voor applicatiegegevens
/// Laadt gebruikers en artikelen van het OData API in plaats van hardcoded data
/// </summary>
public sealed class ConfigurationService
{
    private readonly UserService _userService;
    private readonly ArticleService _articleService;
    private IReadOnlyList<User>? _cachedUsers;
    private IReadOnlyList<Article>? _cachedArticles;

    public ConfigurationService(UserService userService, ArticleService articleService)
    {
        _userService = userService;
        _articleService = articleService;
    }

    /// <summary>
    /// Haalt gebruikers op van de API (met caching)
    /// </summary>
    public async Task<IReadOnlyList<User>> GetUsersAsync()
    {
        if (_cachedUsers != null)
            return _cachedUsers;

        var users = await _userService.GetAllAsync();
        _cachedUsers = users ?? [];
        return _cachedUsers;
    }

    /// <summary>
    /// Haalt artikelen op van de API (met caching)
    /// </summary>
    public async Task<IReadOnlyList<Article>> GetArticlesAsync()
    {
        if (_cachedArticles != null)
            return _cachedArticles;

        var articles = await _articleService.GetAllAsync();
        _cachedArticles = articles ?? [];
        return _cachedArticles;
    }
}



