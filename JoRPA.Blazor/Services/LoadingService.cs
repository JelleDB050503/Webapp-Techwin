namespace JoRPA.Blazor.Services;

/// <summary>
/// Service voor het beheren van loading states in de applicatie
/// </summary>
public sealed class LoadingService
{
    private readonly Dictionary<string, bool> _loadingStates = new();

    /// <summary>
    /// Event dat wordt verhoogd wanneer loading state verandert
    /// </summary>
    public event Action? OnLoadingStateChanged;

    /// <summary>
    /// Geef aan dat een operatie aan het laden is
    /// </summary>
    public void StartLoading(string key = "global")
    {
        _loadingStates[key] = true;
        NotifyStateChanged();
    }

    /// <summary>
    /// Geef aan dat een operatie klaar is met laden
    /// </summary>
    public void StopLoading(string key = "global")
    {
        if (_loadingStates.ContainsKey(key))
        {
            _loadingStates[key] = false;
        }
        NotifyStateChanged();
    }

    /// <summary>
    /// Controleer of een operatie aan het laden is
    /// </summary>
    public bool IsLoading(string key = "global")
    {
        return _loadingStates.TryGetValue(key, out var isLoading) && isLoading;
    }

    /// <summary>
    /// Controleer of enig operatie aan het laden is
    /// </summary>
    public bool IsAnyLoading()
    {
        return _loadingStates.Any(x => x.Value);
    }

    /// <summary>
    /// Reset alle loading states
    /// </summary>
    public void ResetAll()
    {
        _loadingStates.Clear();
        NotifyStateChanged();
    }

    /// <summary>
    /// Helper method om async operatie met loading state af te handelen
    /// </summary>
    public async Task ExecuteAsync(Func<Task> operation, string key = "global")
    {
        try
        {
            StartLoading(key);
            await operation();
        }
        finally
        {
            StopLoading(key);
        }
    }

    /// <summary>
    /// Helper method om async operatie met return value en loading state af te handelen
    /// </summary>
    public async Task<T?> ExecuteAsync<T>(Func<Task<T>> operation, string key = "global") where T : class
    {
        try
        {
            StartLoading(key);
            return await operation();
        }
        finally
        {
            StopLoading(key);
        }
    }

    /// <summary>
    /// Meldt luisteraars dat loading state veranderd is
    /// </summary>
    private void NotifyStateChanged()
    {
        OnLoadingStateChanged?.Invoke();
    }
}

