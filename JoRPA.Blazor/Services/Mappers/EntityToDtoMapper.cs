namespace JoRPA.Blazor.Services.Mappers;
using JoRPA.Blazor.Models;
using JoRPA.Blazor.Models.DTOs;

public static class EntityToDtoMapper
{
    // API Entities
    public static SiteDto ToDto(this Site site)
    {
        return new SiteDto
        {
            Id = site.Id,
            Name = site.Name,
            Address = site.Address,
            ResidentName = site.ResidentName,
            ResidentEmail = site.ResidentEmail,
            ResidentPhone = site.ResidentPhone,
            CityName = site.City?.Name ?? string.Empty,
            Reviews = site.Reviews?.Select(r => r.ToDto()).ToList() ?? []
        };
    }

    public static ReviewDto ToDto(this Review review)
    {
        return new ReviewDto
        {
            Id = review.Id,
            Code = review.Code,
            Name = review.Name,
            Planned = review.Planned,
            ProblemMemo = review.ProblemMemo,
            ResolutionMemo = review.ResolutionMemo
        };
    }

    public static ItemDto ToDto(this Item item)
    {
        return new ItemDto
        {
            Id = item.Id,
            Code = item.Code,
            Name = item.Name,
            IsAvailable = item.IsInstallationStock,
            Quantity = item.QuickOrderQuantity
        };
    }

    public static CustomerDto ToDto(this Customer customer)
    {
        return new CustomerDto
        {
            Id = customer.Id,
            Name = customer.Name,
            Address = customer.Address,
            Email = customer.Email1,
            Phone = customer.Phone1,
            CityName = customer.City?.Name ?? string.Empty
        };
    }

    public static CityDto ToDto(this City city)
    {
        return new CityDto
        {
            Id = city.Id,
            Name = city.Name
        };
    }

    // App Models
    public static WorksiteDto ToDto(this Worksite worksite)
    {
        return new WorksiteDto
        {
            Id = worksite.Id,
            Address = worksite.Address,
            PostalCode = worksite.PostalCode,
            City = worksite.City,
            ContactPerson = worksite.ContactPerson,
            ContactPhone = worksite.ContactPhone,
            ProjectType = worksite.ProjectType.ToString(),
            Status = worksite.Status.ToString(),
            Date = worksite.Date,
            Crew = new List<string>(worksite.Crew),
            Items = worksite.Items.Select(i => i.ToDto()).ToList(),
            Notes = worksite.Notes.Select(n => n.ToDto()).ToList(),
            Materials = worksite.Materials.Select(m => m.ToDto()).ToList(),
            WorkedHours = worksite.WorkedHours.Select(w => w.ToDto()).ToList(),
            Attendance = worksite.Attendance?.ToDto(),
            CustomerName = worksite.CustomerName,
            SignatureData = worksite.SignatureData
        };
    }

    public static InstallationItemDto ToDto(this InstallationItem item)
    {
        return new InstallationItemDto
        {
            Id = item.Id,
            Type = item.Type.ToString(),
            Description = item.Description,
            Floor = item.Floor,
            Location = item.Location,
            Quantity = item.Quantity,
            Status = item.Status.ToString(),
            Remark = item.Remark,
            Photos = item.Photos.Select(p => p.ToDto()).ToList()
        };
    }

    public static PhotoDto ToDto(this Photo photo)
    {
        return new PhotoDto
        {
            Id = photo.Id,
            FileName = photo.FileName,
            ContentType = photo.ContentType,
            FileSize = (int)photo.FileSize,
            CreatedAt = photo.CreatedAt,
            ImageData = photo.ImageData
        };
    }

    public static NoteDto ToDto(this Note note)
    {
        return new NoteDto
        {
            Id = note.Id,
            Text = note.Text,
            Author = note.Author,
            IsFollowUp = note.IsFollowUp,
            CreatedAt = note.CreatedAt,
            AssignedTo = note.AssignedTo
        };
    }

    public static MaterialDto ToDto(this Material material)
    {
        return new MaterialDto
        {
            Id = material.Id,
            ArticleCode = material.ArticleCode,
            Name = material.Name,
            Quantity = material.Quantity,
            Unit = material.Unit,
            PricePerUnit = material.PricePerUnit
        };
    }

    public static WorkedHoursDto ToDto(this WorkedHours workedHours)
    {
        return new WorkedHoursDto
        {
            Id = workedHours.Id,
            Worker = workedHours.Worker,
            Hours = workedHours.Hours,
            Role = workedHours.Role,
            Description = workedHours.Description
        };
    }

    public static WorksiteAttendanceDto ToDto(this WorksiteAttendance attendance)
    {
        return new WorksiteAttendanceDto
        {
            Id = attendance.Id,
            ArrivalTime = attendance.ArrivalTime,
            DepartureTime = attendance.DepartureTime
        };
    }

    public static UserDto ToDto(this User user)
    {
        return new UserDto
        {
            Id = user.Id,
            Name = user.Name,
            Initials = user.Initials,
            Roles = new List<string>(user.Roles)
        };
    }

    public static ArticleDto ToDto(this Article article)
    {
        return new ArticleDto
        {
            Code = article.Code,
            Name = article.Name,
            Unit = article.Unit,
            Price = article.Price
        };
    }

    // Batch conversions
    public static List<SiteDto> ToDto(this List<Site> sites) => sites.Select(s => s.ToDto()).ToList();
    public static List<ReviewDto> ToDto(this List<Review> reviews) => reviews.Select(r => r.ToDto()).ToList();
    public static List<ItemDto> ToDto(this List<Item> items) => items.Select(i => i.ToDto()).ToList();
    public static List<CustomerDto> ToDto(this List<Customer> customers) => customers.Select(c => c.ToDto()).ToList();
    public static List<CityDto> ToDto(this List<City> cities) => cities.Select(c => c.ToDto()).ToList();
    public static List<WorksiteDto> ToDto(this List<Worksite> worksites) => worksites.Select(w => w.ToDto()).ToList();
    public static List<UserDto> ToDto(this List<User> users) => users.Select(u => u.ToDto()).ToList();
    public static List<ArticleDto> ToDto(this List<Article> articles) => articles.Select(a => a.ToDto()).ToList();
}
