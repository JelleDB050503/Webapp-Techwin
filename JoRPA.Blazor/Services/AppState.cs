using JoRPA.Blazor.Models;

[assembly: System.Runtime.CompilerServices.InternalsVisibleTo("JoRPA.Blazor.Tests")]

namespace JoRPA.Blazor.Services;
/// <summary>
/// Singleton-service die globale applicatiestatus beheert
/// 
/// BELANGRIJK: Dit service:
/// - Laadt echte data van OData API (geen hardcoded test data)
/// - Beheert thread-safe cache operaties
/// - Voorkomt memory leaks door proper cleanup bij logout
/// - Implementeert IDisposable voor resource management
/// 
/// Memory management:
/// - Gebruikt lock() voor thread-safe operaties
/// - Kopieert data bij return (geen referenties leaken)
/// - Wist alles bij logout
/// </summary>
public sealed class AppState : IDisposable
{
    // ========== PUBLIC PROPERTIES ==========
    /// <summary>
    /// Huidge geverifieerde gebruiker (null = niet aangemeld)
    /// </summary>
    public User? CurrentUser { get; private set; }
    /// <summary>
    /// Huidge geselecteerde rol van gebruiker (null = niet geselecteerd)
    /// </summary>
    public string? CurrentRole { get; private set; }
    /// <summary>
    /// Geeft aan of data momenteel wordt geladen van API
    /// </summary>
    public bool IsLoadingData { get; private set; } = false;
    /// <summary>
    /// Geeft kopie van alle gecachede werkplaatsen
    /// BELANGRIJK: Kopie, niet referentie (voorkomt external mutation)
    /// </summary>
    public List<Worksite> Worksites
    {
        get
        {
            lock (_cacheLock)
            {
                return new List<Worksite>(_cachedWorksites);
            }
        }
    }
    // ========== PRIVATE CACHE (THREAD-SAFE) ==========
    /// <summary>
    /// Gecachede sites van API
    /// Cache wordt geladen via LoadApiDataAsync
    /// </summary>
    private List<Site> _cachedSites = [];
    /// <summary>
    /// Gecachede producties van API
    /// </summary>
    private List<Production> _cachedProductions = [];
    /// <summary>
    /// Gecachede teams van API
    /// </summary>
    private List<Team> _cachedTeams = [];
    /// <summary>
    /// In-memory opslag van werkplaatsen (per session)
    /// Wordt geladen uit seed data na login
    /// </summary>
    private List<Worksite> _cachedWorksites = [];
    /// <summary>
    /// In-memory opslag van foto's (base64 strings)
    /// Structuur: key = worksiteId|itemId, value = list van Photo objects
    /// Wordt geladen uit device storage of camera
    /// </summary>
    private readonly Dictionary<string, List<Photo>> _photos = [];
    /// <summary>
    /// Lock object voor thread-safe operaties op cache
    /// WAARSCHUWING: Alle _cached* operaties moeten in lock staan
    /// </summary>
    private readonly object _cacheLock = new object();

    // ========== SESSION & SECURITY ==========
    /// <summary>
    /// Session timeout duration in minutes
    /// </summary>
    private const int SESSION_TIMEOUT_MINUTES = 15;

    /// <summary>
    /// Maximum photo size in MB (5 MB)
    /// </summary>
    private const int MAX_PHOTO_SIZE_MB = 5;
    private const int MAX_PHOTO_SIZE_BYTES = MAX_PHOTO_SIZE_MB * 1024 * 1024;

    /// <summary>
    /// Last time user activity was recorded
    /// </summary>
    private DateTime _lastActivityTime = DateTime.UtcNow;
    // ========== EVENTS ==========
    /// <summary>
    /// Event dat afvuurt wanneer API data succesvol is geladen
    /// Subscribers kunnen hun UI refreshen
    /// </summary>
    public event Action? OnDataUpdated;
    // ========== PUBLIC METHODS ==========
    /// <summary>
    /// Stelt de geverifieerde gebruiker in
    /// </summary>
    public void SetCurrentUser(User? user) => CurrentUser = user;
    /// <summary>
    /// Stelt de geselecteerde rol in
    /// </summary>
    public void SetCurrentRole(string? role) => CurrentRole = role;

    /// <summary>
    /// Update activity timestamp (call on every user action)
    /// </summary>
    public void UpdateActivityTime()
    {
        lock (_cacheLock)
        {
            _lastActivityTime = DateTime.UtcNow;
        }
    }

    /// <summary>
    /// Check if session has expired due to inactivity
    /// </summary>
    public bool IsSessionExpired()
    {
        lock (_cacheLock)
        {
            var elapsed = (DateTime.UtcNow - _lastActivityTime).TotalMinutes;
            return elapsed > SESSION_TIMEOUT_MINUTES;
        }
    }
    /// <summary>
    /// KRITIEKE METHOD: Laadt alles API data in cache na succesvol inloggen
    /// 
    /// FLOW:
    /// 1. Set IsLoadingData = true (loading indicator tonen)
    /// 2. Laad sites van API via SiteService.GetAllAsync()
    /// 3. Laad producties van API via ProductionService.GetAllAsync()
    /// 4. Laad teams van API via TeamService.GetAllAsync()
    /// 5. Set IsLoadingData = false
    /// 6. Trigger OnDataUpdated event (UI refresh)
    /// 
    /// FUTURE: Worksites will be derived from Sites/Productions join:
    /// - Worksites represent specific production tasks at a site
    /// - Future implementation should join Sites with Productions where Production.SiteId == Site.Id
    /// - Add worksite validation logic as backend provides more detailed production data
    ///
    /// Exception handling: Logt errors maar werkt door met lege data
    /// </summary>
    public async Task LoadApiDataAsync(
        SiteService siteService, 
        ProductionService productionService, 
        TeamService teamService)
    {
        lock (_cacheLock)
        {
            IsLoadingData = true;
        }
        try
        {
            System.Diagnostics.Debug.WriteLine("=== LoadApiDataAsync started ===");

            // Laad sites van API
            try
            {
                System.Diagnostics.Debug.WriteLine("Loading Sites...");
                var sites = await siteService.GetAllAsync();
                if (sites != null)
                {
                    lock (_cacheLock)
                    {
                        _cachedSites = new List<Site>(sites);
                    }
                    System.Diagnostics.Debug.WriteLine($"✓ Loaded {sites.Count} sites");
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine("⚠ Sites returned null");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"✗ Sites error: {ex.Message}");
            }

            // Laad producties van API
            try
            {
                System.Diagnostics.Debug.WriteLine("Loading Productions...");
                var productions = await productionService.GetAllAsync();
                if (productions != null)
                {
                    lock (_cacheLock)
                    {
                        _cachedProductions = new List<Production>(productions);
                    }
                    System.Diagnostics.Debug.WriteLine($"✓ Loaded {productions.Count} productions");
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine("⚠ Productions returned null");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"✗ Productions error: {ex.Message}");
            }

            // Laad teams van API
            try
            {
                System.Diagnostics.Debug.WriteLine("Loading Teams...");
                var teams = await teamService.GetAllAsync();
                if (teams != null)
                {
                    lock (_cacheLock)
                    {
                        _cachedTeams = new List<Team>(teams);
                    }
                    System.Diagnostics.Debug.WriteLine($"✓ Loaded {teams.Count} teams");
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine("⚠ Teams returned null");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"✗ Teams error: {ex.Message}");
            }

            System.Diagnostics.Debug.WriteLine("=== LoadApiDataAsync completed ===");

            // Trigger event dat data geupdate is
            OnDataUpdated?.Invoke();
        }
        catch (OperationCanceledException)
        {
            System.Diagnostics.Debug.WriteLine("✗ API data load timed out");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"✗ LoadApiDataAsync exception: {ex.Message}");
            System.Diagnostics.Debug.WriteLine($"Stack: {ex.StackTrace}");
        }
        finally
        {
            lock (_cacheLock)
            {
                IsLoadingData = false;
            }
        }
    }
    /// <summary>
    /// Geeft kopie van alle gecachede sites
    /// BELANGRIJK: Kopie, niet referentie (voorkomt external mutation)
    /// </summary>
    public List<Site> GetCachedSites()
    {
        lock (_cacheLock)
        {
            return new List<Site>(_cachedSites);
        }
    }
    /// <summary>
    /// Zoekt site op basis van ID in cache
    /// </summary>
    public Site? GetSiteById(int id)
    {
        lock (_cacheLock)
        {
            return _cachedSites.FirstOrDefault(s => s.Id == id);
        }
    }
    /// <summary>
    /// Geeft kopie van alle gecachede producties
    /// </summary>
    public List<Production> GetCachedProductions()
    {
        lock (_cacheLock)
        {
            return new List<Production>(_cachedProductions);
        }
    }
    /// <summary>
    /// Zoekt productie op basis van ID in cache
    /// </summary>
    public Production? GetProductionById(int id)
    {
        lock (_cacheLock)
        {
            return _cachedProductions.FirstOrDefault(p => p.Id == id);
        }
    }
    /// <summary>
    /// Geeft kopie van alle gecachede teams
    /// </summary>
    public List<Team> GetCachedTeams()
    {
        lock (_cacheLock)
        {
            return new List<Team>(_cachedTeams);
        }
    }
    /// <summary>
    /// Slaat foto (base64 string) op in geheugen
    /// Foto's worden later naar API gestuurd en hier gecached
    /// </summary>
    public void StorePhoto(string siteId, Photo photo)
    {
        lock (_cacheLock)
        {
            if (!_photos.ContainsKey(siteId))
            {
                _photos[siteId] = [];
            }
            _photos[siteId].Add(photo);
        }
    }
    /// <summary>
    /// Haalt alle foto's voor site op (kopie)
    /// </summary>
    public List<Photo> GetStoredPhotos(string siteId)
    {
        lock (_cacheLock)
        {
            if (_photos.TryGetValue(siteId, out var photos))
            {
                return new List<Photo>(photos);
            }
            return [];
        }
    }
    /// <summary>
    /// Verwijdert foto uit geheugen
    /// </summary>
    public bool DeleteStoredPhoto(string siteId, string photoId)
    {
        lock (_cacheLock)
        {
            if (_photos.TryGetValue(siteId, out var photos))
            {
                var photo = photos.FirstOrDefault(p => p.Id == photoId);
                if (photo != null)
                {
                    photos.Remove(photo);
                    return true;
                }
            }
            return false;
        }
    }
    /// <summary>
    /// Zoekt werkplaats op basis van ID
    /// </summary>
    public Worksite? GetWorksite(string id)
    {
        lock (_cacheLock)
        {
            return _cachedWorksites.FirstOrDefault(w => w.Id == id);
        }
    }
    /// <summary>
    /// Voegt foto toe aan werkplaats-item met size validation
    /// Key format: "worksiteId|itemId"
    /// </summary>
    public void AddPhoto(string worksiteId, string itemId, string imageData)
    {
        // Validate size
        if (imageData.Length > MAX_PHOTO_SIZE_BYTES)
        {
            throw new InvalidOperationException(
                $"Photo too large. Maximum size: {MAX_PHOTO_SIZE_MB}MB, " +
                $"Actual size: {Math.Round(imageData.Length / (1024.0 * 1024), 2)}MB");
        }

        lock (_cacheLock)
        {
            var key = $"{worksiteId}|{itemId}";
            if (!_photos.ContainsKey(key))
            {
                _photos[key] = [];
            }
            _photos[key].Add(new Photo
            {
                Id = Guid.NewGuid().ToString(),
                WorksiteId = worksiteId,
                ItemId = itemId,
                FileName = $"photo_{DateTime.Now:yyyyMMdd_HHmmss}.png",
                ContentType = "image/png",
                FileSize = imageData.Length,
                CreatedAt = DateTime.Now,
                ImageData = imageData
            });
        }
    }
    /// <summary>
    /// Haalt alle foto's voor item op (kopie)
    /// Key format: "worksiteId|itemId"
    /// </summary>
    public List<Photo> GetPhotos(string worksiteId, string itemId)
    {
        lock (_cacheLock)
        {
            var key = $"{worksiteId}|{itemId}";
            if (_photos.TryGetValue(key, out var photos))
            {
                return new List<Photo>(photos);
            }
            return [];
        }
    }
    /// <summary>
    /// Verwijdert foto van item
    /// Key format: "worksiteId|itemId"
    /// </summary>
    public bool DeletePhoto(string worksiteId, string itemId, string photoId)
    {
        lock (_cacheLock)
        {
            var key = $"{worksiteId}|{itemId}";
            if (_photos.TryGetValue(key, out var photos))
            {
                var photo = photos.FirstOrDefault(p => p.Id == photoId);
                if (photo != null)
                {
                    photos.Remove(photo);
                    return true;
                }
            }
            return false;
        }
    }
    /// <summary>
    /// Werkt item-status bij
    /// </summary>
    public void UpdateItemStatus(string worksiteId, string itemId, ItemStatus status, string? remark = null, List<string>? photos = null)
    {
        lock (_cacheLock)
        {
            var worksite = _cachedWorksites.FirstOrDefault(w => w.Id == worksiteId);
            if (worksite != null)
            {
                var item = worksite.Items.FirstOrDefault(i => i.Id == itemId);
                if (item != null)
                {
                    item.Status = status;
                    if (remark != null)
                        item.Remark = remark;
                }
            }
        }
    }
    /// <summary>
    /// Werkt werkplaats-status bij
    /// </summary>
    public void UpdateWorksiteStatus(string worksiteId, WorksiteStatus status)
    {
        lock (_cacheLock)
        {
            var worksite = _cachedWorksites.FirstOrDefault(w => w.Id == worksiteId);
            if (worksite != null)
            {
                worksite.Status = status;
            }
        }
    }
    /// <summary>
    /// Voegt notitie toe aan werkplaats
    /// </summary>
    public void AddNote(string worksiteId, string text, string author, bool isFollowUp = false, string? assignedTo = null)
    {
        lock (_cacheLock)
        {
            var worksite = _cachedWorksites.FirstOrDefault(w => w.Id == worksiteId);
            if (worksite != null)
            {
                worksite.Notes.Add(new Note
                {
                    Id = Guid.NewGuid().ToString(),
                    Text = text,
                    Author = author,
                    IsFollowUp = isFollowUp,
                    CreatedAt = DateTime.Now.ToString("HH:mm"),
                    AssignedTo = assignedTo
                });
            }
        }
    }
    /// <summary>
    /// Voegt materiaal toe aan werkplaats
    /// </summary>
    public void AddMaterial(string worksiteId, Article article, int quantity)
    {
        lock (_cacheLock)
        {
            var worksite = _cachedWorksites.FirstOrDefault(w => w.Id == worksiteId);
            if (worksite != null)
            {
                worksite.Materials.Add(new Material
                {
                    Id = Guid.NewGuid().ToString(),
                    ArticleCode = article.Code,
                    Name = article.Name,
                    Quantity = quantity,
                    Unit = article.Unit,
                    PricePerUnit = article.Price
                });
            }
        }
    }
    /// <summary>
    /// Verwijdert materiaal van werkplaats
    /// </summary>
    public void RemoveMaterial(string worksiteId, string materialId)
    {
        lock (_cacheLock)
        {
            var worksite = _cachedWorksites.FirstOrDefault(w => w.Id == worksiteId);
            if (worksite != null)
            {
                var material = worksite.Materials.FirstOrDefault(m => m.Id == materialId);
                if (material != null)
                {
                    worksite.Materials.Remove(material);
                }
            }
        }
    }
    /// <summary>
    /// Voegt gewerkte uren toe aan werkplaats
    /// </summary>
    public void AddWorkedHours(string worksiteId, string worker, decimal hours, string role, string? description = null)
    {
        // Validation: don't add zero or negative hours
        if (hours <= 0)
            return;

        lock (_cacheLock)
        {
            var worksite = _cachedWorksites.FirstOrDefault(w => w.Id == worksiteId);
            if (worksite != null)
            {
                worksite.WorkedHours.Add(new WorkedHours
                {
                    Id = Guid.NewGuid().ToString(),
                    Worker = worker,
                    Hours = hours,
                    Role = role,
                    Description = description
                });
            }
        }
    }
    /// <summary>
    /// Verwijdert gewerkte uren van werkplaats
    /// </summary>
    public void RemoveWorkedHours(string worksiteId, string workedHoursId)
    {
        lock (_cacheLock)
        {
            var worksite = _cachedWorksites.FirstOrDefault(w => w.Id == worksiteId);
            if (worksite != null)
            {
                var workedHours = worksite.WorkedHours.FirstOrDefault(wh => wh.Id == workedHoursId);
                if (workedHours != null)
                {
                    worksite.WorkedHours.Remove(workedHours);
                }
            }
        }
    }
    /// <summary>
    /// Registreert aankomsttijd op werkplaats
    /// </summary>
    public void RegisterArrival(string worksiteId, DateTime arrivalTime)
    {
        lock (_cacheLock)
        {
            var worksite = _cachedWorksites.FirstOrDefault(w => w.Id == worksiteId);
            if (worksite != null)
            {
                if (worksite.Attendance == null)
                {
                    worksite.Attendance = new WorksiteAttendance
                    {
                        Id = Guid.NewGuid().ToString(),
                        ArrivalTime = arrivalTime
                    };
                }
                else
                {
                    worksite.Attendance.ArrivalTime = arrivalTime;
                }
            }
        }
    }
    /// <summary>
    /// Registreert vertrektijd van werkplaats
    /// </summary>
    public void RegisterDeparture(string worksiteId, DateTime departureTime)
    {
        lock (_cacheLock)
        {
            var worksite = _cachedWorksites.FirstOrDefault(w => w.Id == worksiteId);
            if (worksite != null)
            {
                if (worksite.Attendance == null)
                {
                    worksite.Attendance = new WorksiteAttendance
                    {
                        Id = Guid.NewGuid().ToString(),
                        DepartureTime = departureTime
                    };
                }
                else
                {
                    worksite.Attendance.DepartureTime = departureTime;
                }
            }
        }
    }
    /// <summary>
    /// Wist aanwezig/afmaal gegevens van werkplaats
    /// </summary>
    public void ClearAttendance(string worksiteId)
    {
        lock (_cacheLock)
        {
            var worksite = _cachedWorksites.FirstOrDefault(w => w.Id == worksiteId);
            if (worksite != null)
            {
                worksite.Attendance = null;
            }
        }
    }
    /// <summary>
    /// Slaat klanthandtekening op
    /// </summary>
    public void SaveSignature(string worksiteId, string customerName, string signatureData)
    {
        lock (_cacheLock)
        {
            var worksite = _cachedWorksites.FirstOrDefault(w => w.Id == worksiteId);
            if (worksite != null)
            {
                worksite.CustomerName = customerName;
                worksite.SignatureData = signatureData;
                // Mark worksite as completed when signature is saved
                worksite.Status = WorksiteStatus.Completed;
            }
        }
    }
    /// <summary>
    /// KRITIEKE METHOD: Logout en cleanup
    /// 
    /// BELANGRIJK VOOR MEMORY LEAKS:
    /// - Wist alle cache
    /// - Wist alle foto's
    /// - Sluierbuurten events
    /// 
    /// Moet ALTIJD worden aangeroepen bij logout!
    /// </summary>
    public void Logout()
    {
        lock (_cacheLock)
        {
            // Wis gebruiker en rol
            CurrentUser = null;
            CurrentRole = null;
            // Wis alle cache (KRITIEK voor memory management)
            _cachedSites.Clear();
            _cachedSites = [];
            _cachedProductions.Clear();
            _cachedProductions = [];
            _cachedTeams.Clear();
            _cachedTeams = [];
            _cachedWorksites.Clear();
            _cachedWorksites = [];
            // Wis foto's
            foreach (var photoList in _photos.Values)
            {
                photoList.Clear();
            }
            _photos.Clear();
        }
        // Unsubscribe events
        OnDataUpdated = null;
    }

    /// <summary>
    /// Helper method to seed test data (only for unit tests)
    /// Should NOT be used in production code
    /// </summary>
    internal void SeedTestData()
    {
        lock (_cacheLock)
        {
            // Create a sample worksite with items for testing
            var testWorksite = new Worksite
            {
                Id = "worksite-1",
                Address = "123 Test Street",
                City = "Test City",
                PostalCode = "12345",
                ContactPerson = "Test Contact",
                ContactPhone = "555-0123",
                ProjectType = ProjectType.NewBuild,
                Status = WorksiteStatus.Scheduled,
                Date = DateTime.Now.ToString("yyyy-MM-dd"),
                Crew = new List<string> { "John Doe", "Jane Smith" },
                Items = new List<InstallationItem>
                {
                    new InstallationItem
                    {
                        Id = "item-1",
                        Type = ItemType.Window,
                        Description = "Test Window",
                        Floor = "Ground",
                        Location = "Living Room",
                        Quantity = 1,
                        Status = ItemStatus.Pending,
                        Remark = null,
                        Photos = []
                    }
                },
                Notes = [],
                Materials = [],
                WorkedHours = [],
                Attendance = null,
                CustomerName = null,
                SignatureData = null
            };

            _cachedWorksites.Add(testWorksite);
        }
    }

    /// <summary>
    /// Load demo worksites (used in mock mode to populate camera/registration functionality)
    /// Creates realistic worksites with installation items for demo purposes
    /// </summary>
    public void LoadDemoWorksites()
    {
        lock (_cacheLock)
        {
            // Create demo worksites with items for testing camera functionality
            var demoWorksites = new List<Worksite>
            {
                new Worksite
                {
                    Id = "1",
                    Address = "Herengracht 123",
                    City = "Amsterdam",
                    PostalCode = "1015 BK",
                    ContactPerson = "Dhr. A. Bakker",
                    ContactPhone = "020-123456",
                    ProjectType = ProjectType.Renovation,
                    Status = WorksiteStatus.InProgress,
                    Date = DateTime.Now.AddDays(-5).ToString("yyyy-MM-dd"),
                    Crew = new List<string> { "Jan Jansen", "Maria Garcia" },
                    Items = new List<InstallationItem>
                    {
                        new InstallationItem { Id = "1", Type = ItemType.Window, Description = "Glazen raam voorzijde", Floor = "1e verdieping", Location = "Woonkamer", Quantity = 1, Status = ItemStatus.Installed, Remark = "Uitstekend afgewerkt", Photos = [] },
                        new InstallationItem { Id = "2", Type = ItemType.Door, Description = "Voordeur houten frame", Floor = "Begane grond", Location = "Ingang", Quantity = 1, Status = ItemStatus.Pending, Remark = null, Photos = [] },
                        new InstallationItem { Id = "3", Type = ItemType.SlidingDoor, Description = "Schuifdeur balkon", Floor = "1e verdieping", Location = "Slaapkamer", Quantity = 1, Status = ItemStatus.Issue, Remark = "Slot werkt niet goed", Photos = [] }
                    },
                    Notes = new List<Note>(),
                    Materials = new List<Material>(),
                    WorkedHours = new List<WorkedHours>(),
                    Attendance = null,
                    CustomerName = null,
                    SignatureData = null
                },
                new Worksite
                {
                    Id = "2",
                    Address = "Zuidpark 456",
                    City = "Rotterdam",
                    PostalCode = "3076 AK",
                    ContactPerson = "Mevr. M. de Vries",
                    ContactPhone = "010-654321",
                    ProjectType = ProjectType.NewBuild,
                    Status = WorksiteStatus.Scheduled,
                    Date = DateTime.Now.AddDays(10).ToString("yyyy-MM-dd"),
                    Crew = new List<string> { "Peter van den Berg", "Anna Schmidt" },
                    Items = new List<InstallationItem>
                    {
                        new InstallationItem { Id = "4", Type = ItemType.Window, Description = "Groot panoramaraam", Floor = "Begane grond", Location = "Woonkamer", Quantity = 2, Status = ItemStatus.Pending, Remark = null, Photos = [] },
                        new InstallationItem { Id = "5", Type = ItemType.BayWindow, Description = "Erker raam", Floor = "1e verdieping", Location = "Kantoor", Quantity = 1, Status = ItemStatus.Pending, Remark = null, Photos = [] }
                    },
                    Notes = new List<Note>(),
                    Materials = new List<Material>(),
                    WorkedHours = new List<WorkedHours>(),
                    Attendance = null,
                    CustomerName = null,
                    SignatureData = null
                },
                new Worksite
                {
                    Id = "3",
                    Address = "Neude 789",
                    City = "Utrecht",
                    PostalCode = "3511 LJ",
                    ContactPerson = "Dhr. P. van Rijn",
                    ContactPhone = "030-555555",
                    ProjectType = ProjectType.Inspection,
                    Status = WorksiteStatus.Completed,
                    Date = DateTime.Now.AddDays(-2).ToString("yyyy-MM-dd"),
                    Crew = new List<string> { "Jan Jansen" },
                    Items = new List<InstallationItem>
                    {
                        new InstallationItem { Id = "6", Type = ItemType.Window, Description = "Inspectie bestaande ramen", Floor = "Alle niveaus", Location = "Gehele pand", Quantity = 8, Status = ItemStatus.Installed, Remark = "Alle ramen in goede staat", Photos = [] }
                    },
                    Notes = new List<Note>(),
                    Materials = new List<Material>(),
                    WorkedHours = new List<WorkedHours>(),
                    Attendance = null,
                    CustomerName = null,
                    SignatureData = null
                }
            };

            _cachedWorksites.AddRange(demoWorksites);
            System.Diagnostics.Debug.WriteLine($"✓ Loaded {demoWorksites.Count} demo worksites with installation items for camera testing");
        }
    }

    /// <summary>
    /// IDisposable implementation voor proper cleanup
    /// </summary>
    public void Dispose()
    {
        Logout();
        GC.SuppressFinalize(this);
    }
}
