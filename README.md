# JoRPA Blazor Webapp - Techwin

## Beschrijving
Dit is een Blazor WebAssembly-applicatie voor de registratie en beheer van werfsites (JoRPA = Jo Roofing Project Administration).

## Functionaliteiten
- **Gebruikersauthenticatie**: PIN-gebaseerde inloggen met rolselectie (Installer, Team Leader, Backoffice)
- **Werkplaatsbeheer**: Overzicht, details en statusupdates van werfsites
- **Installatieartikelen**: Registratie van ramen, deuren en andere installatieartikelen met statustracering
- **Fotografie**: Apparaatcamera integratie voor opnamen van werfsites
- **Notities & Follow-up**: Notities toevoegen en taken toewijzen
- **Materiaalregistratie**: Bijhouden van gebruikte materialen en kosten
- **Werkuren**: Registratie van gewerkte uren per werknemer
- **Aanwezigheid**: Tracking van aankomst- en vertrektijden
- **Handtekening**: Klanthandtekening voor werfafsluiting
- **Aangepaste taal**: Engels, Frans en Nederlands

## Technologie Stack
- **Framework**: Blazor WebAssembly (.NET 9)
- **UI-componenten**: DevExpress Blazor
- **Styling**: CSS3 met responsive design
- **State Management**: In-memory AppState service
- **Localisatie**: LocalizationService

## Projectstructuur
```
JoRPA.Blazor/
├── Pages/          - Blazor pagina's (Home, Dashboard, Details, etc.)
├── Components/     - Herbruikbare Blazor-componenten
├── Services/       - Business logic services (AppState, Notificatie, etc.)
├── Models/         - Data models
├── Layout/         - Layout-templates
└── wwwroot/        - Static assets
```

## Belangrijkste Services
- **AppState**: Centraal state management voor gebruiker, werfsites en gegevens
- **NotificationService**: Toast notifications
- **LocalizationService**: Multi-language support
- **MapsService**: Google Maps integratie

## Opmerking
Dit is een in-memory implementatie - gegevens gaan verloren bij het herstarten van de app. Voor productiegebruik moet dit worden vervangen door een echte backend-database.
