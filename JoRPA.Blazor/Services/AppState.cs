using JoRPA.Blazor.Models;

namespace JoRPA.Blazor.Services;

/// <summary>
/// Singleton-service die globale applicatiestatus beheert
/// Behandelt gebruikersauthenticatie, werkplaatsgegevens en itemupdates
/// Opmerking: Dit is een in-memory implementatie; gegevens gaan verloren wanneer de app opnieuw wordt opgestart
/// </summary>
public sealed class AppState
{
    /// <summary>
    /// Haalt de huoven geverifieerde gebruiker op (null als niet aangemeld)
    /// </summary>
    public User? CurrentUser { get; private set; }
    
    /// <summary>
    /// Haalt de huidden geselecteerde gebruikersrol op (null als niet geselecteerd)
    /// </summary>
    public string? CurrentRole { get; private set; }
    
    /// <summary>
    /// Haalt de lijst met alle werfsites op die uit seed-gegevens zijn ge\u00efnitialiseerd
    /// </summary>
    public List<Worksite> Worksites { get; } = SeedData.CreateWorksites();
    
    // In-memory photo storage (base64 strings)
    private readonly Dictionary<string, List<Photo>> _photos = [];

    /// <summary>
    /// Stelt de hulingen geverifieerde gebruiker in
    /// </summary>
    public void SetCurrentUser(User? user) => CurrentUser = user;

    /// <summary>
    /// Stelt de huidden gebruikersrol in
    /// </summary>
    public void SetCurrentRole(string? role) => CurrentRole = role;

    /// <summary>
    /// Wist de authenticatiestatus en meldt de gebruiker af
    /// </summary>
    public void Logout()
    {
        CurrentUser = null;
        CurrentRole = null;
    }

    /// <summary>
    /// Haalt een werkplaats op basis van ID op
    /// </summary>
    public Worksite? GetWorksite(string id) => Worksites.FirstOrDefault(x => x.Id == id);

    /// <summary>
    /// Werkt de status van een installatieitem op een werkplaats bij
    /// </summary>
    public void UpdateItemStatus(string worksiteId, string itemId, ItemStatus status, string? remark, List<string>? photos)
    {
        // Zoek de werkplaats op ID
        var worksite = GetWorksite(worksiteId);
        // Zoek het item in de itemlijst van de werkplaats
        var item = worksite?.Items.FirstOrDefault(i => i.Id == itemId);
        if (item is null)
        {
            return;
        }

        // Update het itemstatus (Pending, Installed, Issue)
        item.Status = status;
        // Voeg opmerking toe (bijvoorbeeld: "Vensterframe niet waterdicht")
        item.Remark = remark;
        // Update foto's als deze zijn doorgegeven
        if (photos is not null)
        {
            item.Photos = photos;
        }
    }

    /// <summary>
    /// Voegt een nieuwe notitie of vervolgproces aan een werkplaats toe
    /// </summary>
    public void AddNote(string worksiteId, string text, string author, bool isFollowUp, string? assignedTo)
    {
        // Zoek de werkplaats op ID
        var worksite = GetWorksite(worksiteId);
        if (worksite is null)
        {
            return;
        }

        // Voeg nieuwe notitie toe met unieke ID (gebaseerd op huidae tijd in milliseconden)
        worksite.Notes.Add(new Note
        {
            Id = $"n-{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}",
            Text = text,
            Author = author,
            IsFollowUp = isFollowUp,
            // Registreer het moment waarop de notitie is gemaakt (HH:mm format)
            CreatedAt = DateTime.Now.ToString("HH:mm"),
            // Alleen vervolgacties kunnen aan iemand worden toegewezen
            AssignedTo = isFollowUp ? assignedTo : null
        });
    }

    /// <summary>
    /// Voegt een materiaal/artikel aan de materiaallijst van een werkplaats toe
    /// </summary>
    public void AddMaterial(string worksiteId, Article article, int quantity)
    {
        var worksite = GetWorksite(worksiteId);
        if (worksite is null)
        {
            return;
        }

        worksite.Materials.Add(new Material
        {
            Id = $"m-{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}",
            ArticleCode = article.Code,
            Name = article.Name,
            Quantity = quantity,
            Unit = article.Unit,
            PricePerUnit = article.Price
        });
    }

    /// <summary>
    /// Verwijdert een materiaal uit de materiaallijst van een werkplaats
    /// </summary>
    public void RemoveMaterial(string worksiteId, string materialId)
    {
        var worksite = GetWorksite(worksiteId);
        var material = worksite?.Materials.FirstOrDefault(m => m.Id == materialId);
        if (worksite is null || material is null)
        {
            return;
        }

        worksite.Materials.Remove(material);
    }

    /// <summary>
    /// Registreert gewerkte uren die door een werknemer op een werkplaats zijn geregistreerd
    /// </summary>
    public void AddWorkedHours(string worksiteId, string worker, decimal hours, string role, string? description = null)
    {
        var worksite = GetWorksite(worksiteId);
        if (worksite is null || hours <= 0)
        {
            return;
        }

        worksite.WorkedHours.Add(new WorkedHours
        {
            Id = $"wh-{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}",
            Worker = worker,
            Hours = hours,
            Role = role,
            Description = description
        });
    }

    /// <summary>
    /// Verwijdert een werkuurvermelding van een werkplaats
    /// </summary>
    public void RemoveWorkedHours(string worksiteId, string workedHoursId)
    {
        var worksite = GetWorksite(worksiteId);
        var workedHours = worksite?.WorkedHours.FirstOrDefault(wh => wh.Id == workedHoursId);
        if (worksite is null || workedHours is null)
        {
            return;
        }

        worksite.WorkedHours.Remove(workedHours);
    }

    /// <summary>
    /// Registreert de aankomsttijd voor een werkplaats
    /// </summary>
    public void RegisterArrival(string worksiteId, DateTime arrivalTime)
    {
        var worksite = GetWorksite(worksiteId);
        if (worksite is null)
        {
            return;
        }

        if (worksite.Attendance is null)
        {
            worksite.Attendance = new WorksiteAttendance
            {
                Id = Guid.NewGuid().ToString(),
                ArrivalTime = arrivalTime,
                DepartureTime = null
            };
        }
        else
        {
            worksite.Attendance.ArrivalTime = arrivalTime;
        }
    }

    /// <summary>
    /// Registreert de vertrektijd voor een werkplaats
    /// </summary>
    public void RegisterDeparture(string worksiteId, DateTime departureTime)
    {
        var worksite = GetWorksite(worksiteId);
        if (worksite is null)
        {
            return;
        }

        if (worksite.Attendance is null)
        {
            worksite.Attendance = new WorksiteAttendance
            {
                Id = Guid.NewGuid().ToString(),
                ArrivalTime = null,
                DepartureTime = departureTime
            };
        }
        else
        {
            worksite.Attendance.DepartureTime = departureTime;
        }
    }

    /// <summary>
    /// Wist aanwezigheidsrecords voor een werkplaats
    /// </summary>
    public void ClearAttendance(string worksiteId)
    {
        var worksite = GetWorksite(worksiteId);
        if (worksite is null)
        {
            return;
        }

        worksite.Attendance = null;
    }

    /// <summary>
    /// Bewaart klanthandtekening en markeert werkplaats als voltooid
    /// </summary>
    public void SaveSignature(string worksiteId, string customerName, string signatureData)
    {
        // Zoek de werkplaats op basis van ID
        var worksite = GetWorksite(worksiteId);
        if (worksite is null)
        {
            return;
        }

        // Sla de klantennaam op voor het certificaat
        worksite.CustomerName = customerName;
        // Sla base64-gecodeerde handtekeningsgegevens op (afbeeldingsdata)
        worksite.SignatureData = signatureData;
        // Markeer de werkplaats als voltooid (handtekening = akkoord)
        worksite.Status = WorksiteStatus.Completed;
    }

    /// <summary>
    /// Werkt de totale status van een werkplaats bij
    /// </summary>
    public void UpdateWorksiteStatus(string worksiteId, WorksiteStatus status)
    {
        var worksite = GetWorksite(worksiteId);
        if (worksite is null)
        {
            return;
        }

        worksite.Status = status;
    }


    // Photo management
    // Fotoopslag in memory (slaat basis64-gecodeerde plaatjes op per werkplaats+item combinatie)
    public void AddPhoto(string worksiteId, string itemId, string base64ImageData)
    {
        // Maak unieke sleutel voor deze werkplaats+item combinatie
        var key = $"{worksiteId}_{itemId}";
        // Initialiseer foto-lijst als deze nog niet bestaat
        if (!_photos.ContainsKey(key))
        {
            _photos[key] = [];
        }

        // Voeg nieuwe foto toe met metagegevens
        _photos[key].Add(new Photo
        {
            Id = Guid.NewGuid().ToString(),
            WorksiteId = worksiteId,
            ItemId = itemId,
            // Gebruik timestamp als bestandsnaam (format: YYYYMMDD-HHmmss.png)
            FileName = $"photo-{DateTime.Now:yyyyMMdd-HHmmss}.png",
            ContentType = "image/png",
            FileSize = base64ImageData.Length,
            CreatedAt = DateTime.UtcNow,
            ImageData = base64ImageData
        });
    }

    public List<Photo> GetPhotos(string worksiteId, string itemId)
    {
        // Haal alle foto's op voor deze werkplaats+item combinatie
        var key = $"{worksiteId}_{itemId}";
        return _photos.ContainsKey(key) ? _photos[key] : [];
    }

    public bool DeletePhoto(string worksiteId, string itemId, string photoId)
    {
        // Zoek foto op voor verwijdering
        var key = $"{worksiteId}_{itemId}";
        if (!_photos.ContainsKey(key)) return false;

        var photo = _photos[key].FirstOrDefault(p => p.Id == photoId);
        if (photo is null) return false;

        _photos[key].Remove(photo);
        return true;
    }
}
