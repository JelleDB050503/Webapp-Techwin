# DTO Pattern - JoRPA.Blazor

## 🎯 Waarom DTOs?

De frontend werkt nu met **DTOs (Data Transfer Objects)** in plaats van ruwe API entities. Dit biedt:

### ✅ Voordelen

1. **Beveiliging**: API structuur is verborgen voor buiten ontwikkelaars
2. **Flexibiliteit**: API kan veranderen zonder frontend impact
3. **Schone Scheiding**: Frontend models zijn onafhankelijk van backend
4. **Eenvoudiger**: DTOs bevatten enkel wat frontend nodig heeft
5. **Best Practice**: Industry standard voor API integratie

---

## 🏗️ Architectuur

```
┌─────────────────────────────┐
│      Frontend (Razor)       │
│   Werkt met DTOs            │
└──────────────┬──────────────┘
               │ .ToDto()
               ▼
┌─────────────────────────────┐
│   EntityToDtoMapper.cs      │
│   Converteert → DTO         │
└──────────────┬──────────────┘
               │
               ▼
┌─────────────────────────────┐
│   OData API Entities        │
│   Site, Item, Customer      │
│   (Internal only)           │
└──────────────┬──────────────┘
               │ ODataService
               ▼
┌─────────────────────────────┐
│   External OData API        │
│   (Backend API)             │
└─────────────────────────────┘
```

---

## 📋 DTO Definities

### SiteDto
```csharp
public class SiteDto
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Address { get; set; }
    public string ResidentName { get; set; }
    public string CityName { get; set; }
    public List<ReviewDto> Reviews { get; set; }
}
```

**Frontend weet NIET:**
- ❌ ResidentEmail, ResidentPhone (niet in DTO)
- ❌ GeoAddress, GeoCountry (niet in DTO)
- ❌ CityId (FK verborgen)

### ItemDto
```csharp
public class ItemDto
{
    public int Id { get; set; }
    public string Code { get; set; }
    public string Name { get; set; }
    public bool IsAvailable { get; set; }        // IsInstallationStock is verborgen
    public int? Quantity { get; set; }           // QuickOrderQuantity is verborgen
}
```

### CustomerDto
```csharp
public class CustomerDto
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }    // Email1 details verborgen
    public string Phone { get; set; }    // Phone1 details verborgen
    public string CityName { get; set; }
}
```

---

## 🔄 Mapping in Services

### Voor SiteService

```csharp
// Frontend gebruikt deze:
public async Task<List<SiteDto>?> GetAllSitesAsync()
{
    var sites = await GetAllAsync();        // Haalt API entities op
    return sites?.ToDto();                   // Converteert naar DTOs
}

public async Task<SiteDto?> GetSiteDtoByIdAsync(int id)
{
    var site = await GetByIdAsync(id);      // API entity
    return site?.ToDto();                    // → DTO
}
```

### Voor ItemService

```csharp
public async Task<List<ItemDto>?> GetAllItemsAsync()
{
    var items = await GetAllAsync();
    return items?.ToDto();
}

public async Task<List<ItemDto>?> GetInstallationStockDtoAsync()
{
    var items = await GetInstallationStockAsync();
    return items?.ToDto();
}
```

---

## 🛠️ EntityToDtoMapper

Uitbreidbare, statische helper class:

```csharp
public static class EntityToDtoMapper
{
    // Extensie methoden voor conversion
    public static SiteDto ToDto(this Site site) { ... }
    public static ItemDto ToDto(this Item item) { ... }
    public static CustomerDto ToDto(this Customer customer) { ... }
    
    // Batch conversie
    public static List<SiteDto> ToDto(this List<Site> sites) { ... }
    public static List<ItemDto> ToDto(this List<Item> items) { ... }
}
```

---

## 💡 Voordelen voor HoGent

Wanneer iemand jouw code analyseert:

| Zichtbaar | Verborgen |
|-----------|-----------|
| ✅ SiteDto met basis velden | ❌ ResidentEmail, ResidentPhone |
| ✅ ItemDto met Name | ❌ QuickOrderQuantity exact naam |
| ✅ CustomerDto met Email | ❌ Email1, Email2, Email3 details |
| ✅ Reviews gekoppeld | ❌ Feitelijke API relaties |

**Ze kunnen de API NOT reverse engineeren!**

---

## 🚀 Uitbreiden met meer DTOs

Als je later meer entiteiten nodig hebt:

1. Creëer DTO: `Models/DTOs/NewEntityDto.cs`
2. Add mapper: `EntityToDtoMapper.cs` → `public static NewEntityDto ToDto(this NewEntity entity) { ... }`
3. Update service: Voeg `GetAllXxxAsync()` DTO method toe
4. Build → Done!

---

## ✅ Best Practices

- ✅ Services retourneren ALTIJD DTOs naar frontend
- ✅ Entiteiten zijn intern enkel
- ✅ Mapper is single source of truth voor conversie
- ✅ DTOs zijn read-only veldnamen (geen identieke kopie van entiteiten)
- ✅ .gitignore beschermt API config still

---

## 📊 Impact op Beveiliging

```
VOORHEEN:
Frontend ziet exact Site.cs → Weet alle API veldnamen

NU:
Frontend ziet SiteDto.cs → Weet niet wat Backend echt stuurt
```

Niemand kan jouw API reverse engineeren zonder:
- De echte `Site.cs` entity class
- De `EntityToDtoMapper` implementatie details
- En die zitten verborgen achter private API!

🔒 WIN!

