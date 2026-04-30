namespace JoRPA.Blazor.Services;

/// <summary>
/// Voorbeeld: Hoe JWT Bearer Token werkt in je app
///
/// Dit toont hoe het complete flow werkt van request tot response
/// </summary>
public static class JwtBearerTokenFlowExample
{
    /// <summary>
    /// SCENARIO: Gebruiker laadt Sites pagina voor het EERST
    ///
    /// Flow:
    /// 1. App start → JwtTokenManager wordt geïnstantieerd
    /// 2. Gebruiker klikt "Load Sites"
    /// 3. SiteService.GetAllSitesAsync() wordt aangeroepen
    /// 4. ODataService.GetAsync("Sites") wordt aangeroepen
    /// 5. HttpClientWrapper.GetAsync(url) wordt aangeroepen
    ///    → EnsureAuthorizationHeaderAsync() checkt token:
    ///      - _currentToken = null (nog niet ingelogd)
    ///      - Roept GetOrRefreshTokenAsync() aan
    ///      - Verzend: POST http://localhost:8000/auth/token
    ///      - Ontvang: {"token": "eyJhbGc..."}
    ///      - Opslag: _currentToken = "eyJhbGc..."
    ///      - Expiry: _tokenExpiredAt = Nu + 15 minuten
    /// 6. Voeg header toe: Authorization: Bearer eyJhbGc...
    /// 7. Verzend: GET http://localhost:8000/OData/Sites
    /// 8. Ontvang: 200 OK + Sites data
    ///
    /// TOTALE TIJD: ~200-300ms (1x token request + 1x data request)
    /// </summary>
    public static void FirstLoadExample()
    {
        // Pseudocode - dit gebeurt automatisch!

        // 1. JwtTokenManager.GetOrRefreshTokenAsync()
        // if (_currentToken == null) {
        //     POST /auth/token
        //     response: {"token": "eyJ..."}
        //     _currentToken = "eyJ..."
        // }

        // 2. HttpClientWrapper.GetAsync("/OData/Sites")
        // Authorization: Bearer eyJ...

        // 3. Response: 200 OK
        // Body: [{"id": 1, "name": "Site A"}, ...]
    }

    /// <summary>
    /// SCENARIO: Gebruiker laadt Sites pagina 5 minuten LATER
    ///
    /// Flow:
    /// 1. Gebruiker klikt "Refresh Sites"
    /// 2. SiteService.GetAllSitesAsync() wordt aangeroepen
    /// 3. HttpClientWrapper.GetAsync(url) wordt aangeroepen
    ///    → EnsureAuthorizationHeaderAsync() checkt token:
    ///      - _currentToken = "eyJ..." (nog beschikbaar)
    ///      - IsTokenExpired()?
    ///        * Expiry = 15:15, Nu = 15:05
    ///        * Nee, token is nog geldig!
    ///      - Gebruik bestaande token
    /// 4. Voeg header toe: Authorization: Bearer eyJ...
    /// 5. Verzend: GET http://localhost:8000/OData/Sites
    /// 6. Ontvang: 200 OK + Sites data
    ///
    /// TOTALE TIJD: ~100-150ms (direct data request, geen token refresh)
    /// </summary>
    public static void SecondLoadWithinFifteenMinutesExample()
    {
        // Pseudocode - dit gebeurt automatisch!

        // 1. JwtTokenManager.GetOrRefreshTokenAsync()
        // if (_currentToken != null && !IsTokenExpired()) {
        //     return _currentToken  // <- Reuse existing token!
        // }

        // 2. HttpClientWrapper.GetAsync("/OData/Sites")
        // Authorization: Bearer eyJ...  // <- Same token as before

        // 3. Response: 200 OK
        // Body: [{"id": 1, "name": "Site A"}, ...]
    }

    /// <summary>
    /// SCENARIO: Gebruiker laadt Sites pagina 14 MINUTEN LATER
    ///
    /// Flow:
    /// 1. Gebruiker klikt "Refresh Sites"
    /// 2. SiteService.GetAllSitesAsync() wordt aangeroepen
    /// 3. HttpClientWrapper.GetAsync(url) wordt aangeroepen
    ///    → EnsureAuthorizationHeaderAsync() checkt token:
    ///      - _currentToken = "eyJ..." (nog beschikbaar)
    ///      - IsTokenExpired()?
    ///        * Expiry = 15:15
    ///        * Threshold = 15:14 (1 minuut voor expiry)
    ///        * Nu = 15:14
    ///        * Ja! Token expireert straks - VERNIEUW NU!
    ///      - Roept RefreshTokenAsync() aan
    ///      - Verzend: POST http://localhost:8000/auth/token
    ///      - Ontvang: {"token": "eyJuZXc..."}
    ///      - Opslag: _currentToken = "eyJuZXc..." (NEW TOKEN!)
    ///      - Expiry: _tokenExpiredAt = Nu + 15 minuten
    /// 4. Voeg header toe: Authorization: Bearer eyJuZXc... (NEW!)
    /// 5. Verzend: GET http://localhost:8000/OData/Sites
    /// 6. Ontvang: 200 OK + Sites data
    ///
    /// TOTALE TIJD: ~200-300ms (1x NEW token request + 1x data request)
    /// VOORDEEL: User merkt NIETS van token refresh! Automatisch!
    /// </summary>
    public static void AutomaticRefreshBeforeExpiry()
    {
        // Pseudocode - dit gebeurt automatisch!

        // 1. JwtTokenManager.GetOrRefreshTokenAsync()
        // if (_currentToken != null && !IsTokenExpired()) {
        //     return _currentToken
        // } else if (IsTokenExpired() || _currentToken == null) {
        //     POST /auth/token  // <- REFRESH!
        //     response: {"token": "eyJuZXc..."}
        //     _currentToken = "eyJuZXc..."
        //     return _currentToken
        // }

        // 2. HttpClientWrapper.GetAsync("/OData/Sites")
        // Authorization: Bearer eyJuZXc...  // <- NEW TOKEN!

        // 3. Response: 200 OK
        // Body: [{"id": 1, "name": "Site A"}, ...]
    }

    /// <summary>
    /// SCENARIO: Token refresh MISLUKT (backend offline)
    ///
    /// Flow:
    /// 1. Token expireert straks
    /// 2. HttpClientWrapper.GetAsync(url) wordt aangeroepen
    ///    → EnsureAuthorizationHeaderAsync() checkt token:
    ///      - IsTokenExpired() = true
    ///      - Roept RefreshTokenAsync() aan
    ///      - Verzend: POST http://localhost:8000/auth/token
    ///      - ERROR: 503 Service Unavailable
    ///      - Log: "JWT token refresh mislukt"
    ///      - _currentToken blijft leeg
    ///      - return null
    /// 3. Authorization header wordt NIET ingesteld
    /// 4. Verzend: GET http://localhost:8000/OData/Sites
    ///    (zonder Authorization header!)
    /// 5. Ontvang: 401 Unauthorized
    /// 6. Error handling toont melding aan gebruiker
    ///
    /// GEBRUIKER ZIET: "Authenticatie mislukt - check verbinding"
    /// </summary>
    public static void TokenRefreshFailsExample()
    {
        // Pseudocode - dit gebeurt automatisch!

        // 1. JwtTokenManager.RefreshTokenAsync()
        // try {
        //     POST /auth/token
        //     ERROR: 503
        //     _errorService.HandleError("JWT token refresh mislukt: 503")
        //     return null
        // }

        // 2. HttpClientWrapper.GetAsync("/OData/Sites")
        // NO Authorization header added!

        // 3. Response: 401 Unauthorized
        // ErrorService handles the error
    }

    /// <summary>
    /// DEBUG: Hoe je token status checkt
    /// </summary>
    public static void DebugTokenStatus()
    {
        // Inject JwtTokenManager in je service:
        // public MyService(JwtTokenManager tokenManager) { ... }

        // Check current token:
        // var token = tokenManager.GetCurrentToken();
        // Debug.WriteLine($"Current token: {token?.Substring(0, 20)}...");

        // Check if valid:
        // if (tokenManager.HasValidToken()) {
        //     Debug.WriteLine("Token is geldig!");
        // } else {
        //     Debug.WriteLine("Token verlopen of niet beschikbaar");
        // }

        // Manual refresh:
        // var newToken = await tokenManager.GetOrRefreshTokenAsync();
        // Debug.WriteLine($"New token: {newToken?.Substring(0, 20)}...");

        // Logout:
        // tokenManager.ClearToken();
    }

    /// <summary>
    /// TIMELINE: Token lifecycle
    ///
    /// 15:00 - Token request (user loads page)
    ///   POST /auth/token → 200 OK
    ///   _currentToken = "eyJ..." (NEW)
    ///   _tokenExpiredAt = 15:15
    ///
    /// 15:05 - User refreshes data
    ///   Token still valid (expires at 15:15)
    ///   Reuse token from memory
    ///   GET /OData/Sites with Bearer eyJ...
    ///
    /// 15:10 - User refreshes data
    ///   Token still valid (expires at 15:15)
    ///   Reuse token from memory
    ///   GET /OData/Sites with Bearer eyJ...
    ///
    /// 15:14 - User refreshes data
    ///   IsTokenExpired() returns TRUE!
    ///   (Expiry 15:15, Threshold 15:14, Now 15:14)
    ///   AUTOMATIC REFRESH:
    ///     POST /auth/token → 200 OK
    ///     _currentToken = "eyJnZXc..." (NEW)
    ///     _tokenExpiredAt = 15:29
    ///   GET /OData/Sites with Bearer eyJnZXc...
    ///
    /// 15:19 - User refreshes data
    ///   Token still valid (expires at 15:29)
    ///   Reuse token from memory
    ///   GET /OData/Sites with Bearer eyJnZXc...
    ///
    /// 15:28 - User refreshes data
    ///   IsTokenExpired() returns TRUE!
    ///   AUTOMATIC REFRESH: (cycle repeats...)
    /// </summary>
    public static void TokenLifecycleTimeline() { }
}

