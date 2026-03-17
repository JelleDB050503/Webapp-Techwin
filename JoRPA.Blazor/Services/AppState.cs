using JoRPA.Blazor.Models;

namespace JoRPA.Blazor.Services;

public sealed class AppState
{
    public User? CurrentUser { get; private set; }
    public string? CurrentRole { get; private set; }
    public List<Worksite> Worksites { get; } = SeedData.CreateWorksites();
    
    // In-memory photo storage (base64 strings)
    private readonly Dictionary<string, List<Photo>> _photos = [];

    public void SetCurrentUser(User? user) => CurrentUser = user;

    public void SetCurrentRole(string? role) => CurrentRole = role;

    public void Logout()
    {
        CurrentUser = null;
        CurrentRole = null;
    }

    public Worksite? GetWorksite(string id) => Worksites.FirstOrDefault(x => x.Id == id);

    public void UpdateItemStatus(string worksiteId, string itemId, ItemStatus status, string? remark, List<string>? photos)
    {
        var worksite = GetWorksite(worksiteId);
        var item = worksite?.Items.FirstOrDefault(i => i.Id == itemId);
        if (item is null)
        {
            return;
        }

        item.Status = status;
        item.Remark = remark;
        if (photos is not null)
        {
            item.Photos = photos;
        }
    }

    public void AddNote(string worksiteId, string text, string author, bool isFollowUp, string? assignedTo)
    {
        var worksite = GetWorksite(worksiteId);
        if (worksite is null)
        {
            return;
        }

        worksite.Notes.Add(new Note
        {
            Id = $"n-{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}",
            Text = text,
            Author = author,
            IsFollowUp = isFollowUp,
            CreatedAt = DateTime.Now.ToString("HH:mm"),
            AssignedTo = isFollowUp ? assignedTo : null
        });
    }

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

    public void ClearAttendance(string worksiteId)
    {
        var worksite = GetWorksite(worksiteId);
        if (worksite is null)
        {
            return;
        }

        worksite.Attendance = null;
    }

    public void SaveSignature(string worksiteId, string customerName, string signatureData)
    {
        var worksite = GetWorksite(worksiteId);
        if (worksite is null)
        {
            return;
        }

        worksite.CustomerName = customerName;
        worksite.SignatureData = signatureData;
        worksite.Status = WorksiteStatus.Completed;
    }

    public void UpdateWorksiteStatus(string worksiteId, WorksiteStatus status)
    {
        var worksite = GetWorksite(worksiteId);
        if (worksite is null)
        {
            return;
        }

        worksite.Status = status;
    }

    public void ReopenWorksite(string worksiteId)
    {
        var worksite = GetWorksite(worksiteId);
        if (worksite is null || worksite.Status != WorksiteStatus.Completed)
        {
            return;
        }

        worksite.Status = WorksiteStatus.InProgress;
    }

    // Photo management
    public void AddPhoto(string worksiteId, string itemId, string base64ImageData)
    {
        var key = $"{worksiteId}_{itemId}";
        if (!_photos.ContainsKey(key))
        {
            _photos[key] = [];
        }

        _photos[key].Add(new Photo
        {
            Id = Guid.NewGuid().ToString(),
            WorksiteId = worksiteId,
            ItemId = itemId,
            FileName = $"photo-{DateTime.Now:yyyyMMdd-HHmmss}.png",
            ContentType = "image/png",
            FileSize = base64ImageData.Length,
            CreatedAt = DateTime.UtcNow,
            ImageData = base64ImageData
        });
    }

    public List<Photo> GetPhotos(string worksiteId, string itemId)
    {
        var key = $"{worksiteId}_{itemId}";
        return _photos.ContainsKey(key) ? _photos[key] : [];
    }

    public bool DeletePhoto(string worksiteId, string itemId, string photoId)
    {
        var key = $"{worksiteId}_{itemId}";
        if (!_photos.ContainsKey(key)) return false;

        var photo = _photos[key].FirstOrDefault(p => p.Id == photoId);
        if (photo is null) return false;

        _photos[key].Remove(photo);
        return true;
    }
}
