# JoRPA Blazor Frontend - Setup Guide

## ⚠️ WICHTIG: API CONFIGURATIE VEREIST

Dit project is een **Blazor WebAssembly frontend** die communiceert met een externe **OData API**.

### 🔒 Beveiligingsnotitie
API-endpointen, credentials en gevoelige configuratie zijn **opzettelijk verwijderd** uit dit repository.

---

## 📋 Vereisten

- .NET 9.0 SDK of hoger
- Visual Studio 2022 of een compatibele code editor
- Toegang tot een werkende OData API backend

---

## 🔧 Configuratie Stappen

### 1. API Endpoint Instellen

Bewerk het bestand: `wwwroot/appsettings.Development.json` (voor lokale development)

```json
{
  "ApiSettings": {
    "BaseUrl": "http://localhost:8800",  // <-- VERVANG MET JOUW API URL
    "ODataRoot": "OData",
    "Timeout": 30,
    "MaxRetries": 3,
    "EnableLogging": true
  }
}
```

**Voorbeeld waarden:**
- Local development: `http://localhost:8800`
- Remote server: `https://api.example.com`

### 2. OData API Vereisten

De backend API moet de volgende OData endpoints implementeren:

- `GET /OData/Sites` - Werven/werkplaatsen
- `GET /OData/Sites(id)` - Site details
- `GET /OData/Customers` - Klanten
- `GET /OData/Reviews` - Beoordelingen
- `GET /OData/Item` - Installatie items
- `GET /OData/CityLanguages` - Steden en talen

### 3. Toepassing Starten

```bash
# Development mode
dotnet watch run

# Of build en run
dotnet build
dotnet run
```

Navigeer naar: `https://localhost:5001`

---

## 🧪 Test Data

Het project bevat hardcoded test data voor:
- **Users**: 1 Admin gebruiker (PIN: 1234)
- **Articles**: 4 standaard materialen

Dit zijn **ontwikkelings-placeholder's** en moeten via API geladen worden in productie.

---

## 📁 Project Structuur

```
JoRPA.Blazor/
├── Pages/
│   ├── Dashboard.razor          # Werkplaatsen overzicht
│   ├── WorksiteDetail.razor     # Werkplaats details
│   ├── ItemRegistration.razor   # Item registratie
│   ├── RoleSelection.razor      # Rolselectie
│   └── Signature.razor          # Klanthandtekening
├── Services/
│   ├── SiteService.cs           # Site CRUD (van API)
│   ├── ItemService.cs           # Item CRUD (van API)
│   ├── CustomerService.cs       # Customer CRUD (van API)
│   ├── ODataService.cs          # OData base service
│   └── AppState.cs              # Global state management
└── Models/
    ├── ApiModels.cs             # OData entities
    └── AppModels.cs             # Frontend models
```

---

## 🚀 Build voor Productie

```bash
dotnet publish -c Release
```

Output vindt u in: `bin/Release/net9.0/publish/wwwroot/`

---

## 📞 Troubleshooting

### "API connection failed"
1. Controleer of `BaseUrl` in appsettings correct is
2. Zorg dat de backend API draait en bereikbaar is
3. Controleer CORS instellingen op de API

### "OData endpoints not found"
Zorg dat je backend alle vereiste endpoints implementeert (zie boven)

### "Build errors"
```bash
dotnet clean
dotnet restore
dotnet build
```

---

## 📝 Notities

- Dit project bevat **geen private API credentials** in de code
- Alle sensibele configuratie moet in `appsettings.{environment}.json` worden ingesteld
- **Commit nooit** appsettings files met echte credentials!

