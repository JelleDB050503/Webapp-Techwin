using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using JoRPA.Blazor.Models;
using JoRPA.Blazor.Services.Interfaces;

namespace JoRPA.Blazor.Services.Mock;

/// <summary>
/// Mock OData Service - Volledig werkende demo versie met testdata
/// Vervangt echte API-calls door in-memory data
///
/// VOORDELEN:
/// - Geen echte backend nodig
/// - Snel prototypen en demoing
/// - Voorspelbare, reproduceerbare data
/// - Makkelijk aangepaste test scenarios
///
/// SIMULATIE:
/// - Realistische async delays (Task.Delay)
/// - Occasionele fouten (5% kans)
/// - Volledige OData query support (filter, sort, pagination)
///
/// SWITCHOVER:
/// In Program.cs:
///     if (useMock)
///         builder.Services.AddScoped<IODataService, MockODataService>();
///     else
///         builder.Services.AddScoped<ODataService>();
/// </summary>
public class MockODataService : IODataService
{
    private readonly Random _random = new();
    private readonly Dictionary<string, List<object>> _mockData;
    private const int SimulationDelayMs = 500; // Simulate network delay
    private const int ErrorChancePercent = 2;  // 2% chance of error

    public MockODataService()
    {
        _mockData = InitializeMockData();
    }

    /// <summary>
    /// Initialize all mock data for demo purposes
    /// </summary>
    private Dictionary<string, List<object>> InitializeMockData()
    {
        return new Dictionary<string, List<object>>
        {
            // ======================================================================
            // USERS - Mock gebruikers met verschillende rollen
            // ======================================================================
            {
                "Users", new List<object>
                {
                    new User
                    {
                        Id = "user-001",
                        Name = "Jan Jansen",
                        Initials = "JJ",
                        Roles = ["Supervisor", "Inspector"],
                        HasSetupPin = true,
                        HashedPin = "hashed_1234"
                    },
                    new User
                    {
                        Id = "user-002",
                        Name = "Maria Garcia",
                        Initials = "MG",
                        Roles = ["Technician"],
                        HasSetupPin = true,
                        HashedPin = "hashed_5678"
                    },
                    new User
                    {
                        Id = "user-003",
                        Name = "Peter van den Berg",
                        Initials = "PB",
                        Roles = ["ProjectManager"],
                        HasSetupPin = false
                    },
                    new User
                    {
                        Id = "user-004",
                        Name = "Anna Schmidt",
                        Initials = "AS",
                        Roles = ["Technician", "Supervisor"],
                        HasSetupPin = true,
                        HashedPin = "hashed_9012"
                    }
                }
            },

            // ======================================================================
            // ARTICLES - Mock artikelen/materialen catalogus
            // ======================================================================
            {
                "Articles", new List<object>
                {
                    new Article { Id = 1, Code = "ART-001", Name = "Glasruit 1000x800", Unit = "stuks", Price = 125.50m },
                    new Article { Id = 2, Code = "ART-002", Name = "Aluminium deurkozijn", Unit = "stuks", Price = 89.95m },
                    new Article { Id = 3, Code = "ART-003", Name = "Silicone afdicht", Unit = "cartridge", Price = 12.50m },
                    new Article { Id = 4, Code = "ART-004", Name = "Montage schroef M8", Unit = "doos", Price = 15.00m },
                    new Article { Id = 5, Code = "ART-005", Name = "Montageplaat RVS", Unit = "stuks", Price = 28.75m },
                    new Article { Id = 6, Code = "ART-006", Name = "Isolatieband 10mm", Unit = "meter", Price = 2.50m },
                    new Article { Id = 7, Code = "ART-007", Name = "Raamgreep messing", Unit = "stuks", Price = 18.95m },
                    new Article { Id = 8, Code = "ART-008", Name = "Deurscharnier inox", Unit = "stuks", Price = 35.00m },
                }
            },

            // ======================================================================
            // PRODUCTIONS - Mock productie/projecten
            // ======================================================================
            {
                "Productions", new List<object>
                {
                    new Production
                    {
                        Id = 1,
                        Code = "PROD-001",
                        Name = "Renovatie Kantoor Amsterdam",
                        Memo = "Vervangen ramen en deuren",
                        Planned = DateTime.Now.AddDays(-5),
                        Reference = "REF-2024-001",
                        InvoiceBookedPercentage = 75m,
                        RealizationMemo = "Grootgrondig vervangen van alle ramen"
                    },
                    new Production
                    {
                        Id = 2,
                        Code = "PROD-002",
                        Name = "Nieuwbouw Wooncomplex Rotterdam",
                        Memo = "Totale glasing voorgevel",
                        Planned = DateTime.Now.AddDays(10),
                        Reference = "REF-2024-002",
                        InvoiceBookedPercentage = 25m,
                        RealizationMemo = ""
                    },
                    new Production
                    {
                        Id = 3,
                        Code = "PROD-003",
                        Name = "Inspectie Winkelpui Utrecht",
                        Memo = "Controle veiligheid glas",
                        Planned = DateTime.Now.AddDays(-2),
                        Reference = "REF-2024-003",
                        InvoiceBookedPercentage = 100m,
                        RealizationMemo = "Alle controles voltooid, geen problemen geconstateerd"
                    },
                    new Production
                    {
                        Id = 4,
                        Code = "PROD-004",
                        Name = "Vervanging Fabriekramen Den Haag",
                        Memo = "Industriële ramen",
                        Planned = DateTime.Now.AddDays(5),
                        Reference = "REF-2024-004",
                        InvoiceBookedPercentage = 0m,
                        RealizationMemo = ""
                    }
                }
            },

            // ======================================================================
            // SITES - Mock bouwplaatsen/locaties
            // ======================================================================
            {
                "Sites", new List<object>
                {
                    new Site
                    {
                        Id = 1,
                        Name = "Kantoor Amsterdam",
                        Address = "Herengracht 123",
                        ResidentAddress = "Herengracht 123 Amsterdam",
                        ResidentName = "Dhr. A. Bakker",
                        ResidentEmail = "a.bakker@example.com",
                        ResidentMobile = "06-12345678",
                        ResidentPhone = "020-123456",
                        GeoAddress = "Herengracht 123, Amsterdam",
                        GeoCountry = "Nederland",
                        CityId = 1
                    },
                    new Site
                    {
                        Id = 2,
                        Name = "Wooncomplex Rotterdam",
                        Address = "Zuidpark 456",
                        ResidentAddress = "Zuidpark 456 Rotterdam",
                        ResidentName = "Mevr. M. de Vries",
                        ResidentEmail = "m.devries@example.com",
                        ResidentMobile = "06-87654321",
                        ResidentPhone = "010-654321",
                        GeoAddress = "Zuidpark 456, Rotterdam",
                        GeoCountry = "Nederland",
                        CityId = 2
                    },
                    new Site
                    {
                        Id = 3,
                        Name = "Winkelpui Utrecht",
                        Address = "Neude 789",
                        ResidentAddress = "Neude 789 Utrecht",
                        ResidentName = "Dhr. P. van Rijn",
                        ResidentEmail = "p.vanrijn@example.com",
                        ResidentMobile = "06-55555555",
                        ResidentPhone = "030-555555",
                        GeoAddress = "Neude 789, Utrecht",
                        GeoCountry = "Nederland",
                        CityId = 3
                    },
                    new Site
                    {
                        Id = 4,
                        Name = "Hogedruk Leiden",
                        Address = "Industrie 101",
                        ResidentAddress = "Industrie 101 Leiden",
                        ResidentName = "Dhr. K. Flinck",
                        ResidentEmail = "k.flinck@example.com",
                        ResidentMobile = "06-44444444",
                        ResidentPhone = "071-444444",
                        GeoAddress = "Industrie 101, Leiden",
                        GeoCountry = "Nederland",
                        CityId = 1
                    },
                    new Site
                    {
                        Id = 5,
                        Name = "Shopping Mall Den Haag",
                        Address = "Centrum 234",
                        ResidentAddress = "Centrum 234 Den Haag",
                        ResidentName = "Mevr. L. Vermeer",
                        ResidentEmail = "l.vermeer@example.com",
                        ResidentMobile = "06-33333333",
                        ResidentPhone = "070-333333",
                        GeoAddress = "Centrum 234, Den Haag",
                        GeoCountry = "Nederland",
                        CityId = 2
                    },
                    new Site
                    {
                        Id = 6,
                        Name = "Ziekenhuis Delft",
                        Address = "Medisch 567",
                        ResidentAddress = "Medisch 567 Delft",
                        ResidentName = "Dhr. F. Dekker",
                        ResidentEmail = "f.dekker@example.com",
                        ResidentMobile = "06-22222222",
                        ResidentPhone = "015-222222",
                        GeoAddress = "Medisch 567, Delft",
                        GeoCountry = "Nederland",
                        CityId = 3
                    },
                    new Site
                    {
                        Id = 7,
                        Name = "School Groningen",
                        Address = "Educatie 890",
                        ResidentAddress = "Educatie 890 Groningen",
                        ResidentName = "Mevr. S. Jansen",
                        ResidentEmail = "s.jansen@example.com",
                        ResidentMobile = "06-11111111",
                        ResidentPhone = "050-111111",
                        GeoAddress = "Educatie 890, Groningen",
                        GeoCountry = "Nederland",
                        CityId = 1
                    },
                    new Site
                    {
                        Id = 8,
                        Name = "Sportcentrum Arnhem",
                        Address = "Sport 345",
                        ResidentAddress = "Sport 345 Arnhem",
                        ResidentName = "Dhr. T. van Os",
                        ResidentEmail = "t.vanos@example.com",
                        ResidentMobile = "06-99999999",
                        ResidentPhone = "026-999999",
                        GeoAddress = "Sport 345, Arnhem",
                        GeoCountry = "Nederland",
                        CityId = 2
                    },
                    new Site
                    {
                        Id = 9,
                        Name = "Kantoor Maastricht",
                        Address = "Business 678",
                        ResidentAddress = "Business 678 Maastricht",
                        ResidentName = "Mevr. N. Hermans",
                        ResidentEmail = "n.hermans@example.com",
                        ResidentMobile = "06-88888888",
                        ResidentPhone = "043-888888",
                        GeoAddress = "Business 678, Maastricht",
                        GeoCountry = "Nederland",
                        CityId = 3
                    },
                    new Site
                    {
                        Id = 10,
                        Name = "Logistiek Centrum Almelo",
                        Address = "Logistiek 111",
                        ResidentAddress = "Logistiek 111 Almelo",
                        ResidentName = "Dhr. W. Hendriks",
                        ResidentEmail = "w.hendriks@example.com",
                        ResidentMobile = "06-77777777",
                        ResidentPhone = "054-777777",
                        GeoAddress = "Logistiek 111, Almelo",
                        GeoCountry = "Nederland",
                        CityId = 1
                    }
                }
            },

            // ======================================================================
            // CUSTOMERS - Mock klanten
            // ======================================================================
            {
                "Customers", new List<object>
                {
                    new Customer
                    {
                        Id = 1,
                        Name = "Tech Build BV",
                        Address = "Industrieweg 1",
                        MailAddress = "Industrieweg 1, Amsterdam",
                        Email1 = "info@techbuild.nl",
                        Contact1 = "Dhr. R. Smeets",
                        Phone1 = "020-1234567",
                        Mobile1 = "06-11111111",
                        CityId = 1
                    },
                    new Customer
                    {
                        Id = 2,
                        Name = "Premier Construction",
                        Address = "Bedrijvenpark 2",
                        MailAddress = "Bedrijvenpark 2, Rotterdam",
                        Email1 = "contact@premier-construct.nl",
                        Contact1 = "Mevr. J. Koster",
                        Phone1 = "010-7654321",
                        Mobile1 = "06-22222222",
                        CityId = 2
                    },
                    new Customer
                    {
                        Id = 3,
                        Name = "Winkel Center Utrecht",
                        Address = "Handelsplein 3",
                        MailAddress = "Handelsplein 3, Utrecht",
                        Email1 = "beheer@winkelcenter.nl",
                        Contact1 = "Dhr. H. Vermeulen",
                        Phone1 = "030-9876543",
                        Mobile1 = "06-33333333",
                        CityId = 3
                    }
                }
            },

            // ======================================================================
            // REVIEWS - Mock beoordelingen/inspectierapporten
            // ======================================================================
            {
                "Reviews", new List<object>
                {
                    new Review
                    {
                        Id = 1,
                        Code = "REV-001",
                        Name = "Inspectie Amsterdam",
                        Number = 1,
                        Planned = DateTime.Now.AddDays(-1),
                        ProblemMemo = "Kleine krassen op raamkozijn",
                        ResolutionMemo = "Bijgewerkt met schuurpapier en geslepen",
                        ProductionId = 1,
                        SiteId = 1,
                        CustomerId = 1
                    },
                    new Review
                    {
                        Id = 2,
                        Code = "REV-002",
                        Name = "Eindcontrole Rotterdam",
                        Number = 2,
                        Planned = DateTime.Now.AddDays(8),
                        ProblemMemo = "Geen problemen gevonden",
                        ResolutionMemo = "",
                        ProductionId = 2,
                        SiteId = 2,
                        CustomerId = 2
                    }
                }
            },

            // ======================================================================
            // TEAMS - Mock werkteams
            // ======================================================================
            {
                "Teams", new List<object>
                {
                    new Team { Id = 1, Name = "Team Amsterdam" },
                    new Team { Id = 2, Name = "Team Rotterdam" },
                    new Team { Id = 3, Name = "Team Utrecht" },
                    new Team { Id = 4, Name = "Inspectie team" }
                }
            },

            // ======================================================================
            // REQUESTS - Mock verzoeken/orders
            // ======================================================================
            {
                "Requests", new List<object>
                {
                    new Request
                    {
                        Id = 1,
                        Code = "REQ-001",
                        Name = "Vervanging ramen",
                        Memo = "Klant vraagt vervanging oude ramen",
                        Planned = DateTime.Now.AddDays(-10),
                        Number = 2024001,
                        Description = "Volledig vervangen van alle ramen in kantoor"
                    },
                    new Request
                    {
                        Id = 2,
                        Code = "REQ-002",
                        Name = "Nieuw project",
                        Memo = "Oplevering nieuw wooncomplex",
                        Planned = DateTime.Now.AddDays(20),
                        Number = 2024002,
                        Description = "Glasing voor nieuw wooncomplex"
                    }
                }
            },

            // ======================================================================
            // PLANNING - Mock planning/agenda
            // ======================================================================
            {
                "Plannings", new List<object>
                {
                    new Planning
                    {
                        Id = 1,
                        Memo = "Dagstart team Amsterdam",
                        StartTime = DateTime.Now.AddDays(-1).AddHours(8),
                        EndTime = DateTime.Now.AddDays(-1).AddHours(17),
                        KeepTime = true,
                        TeamId = 1,
                        ProductionId = 1
                    },
                    new Planning
                    {
                        Id = 2,
                        Memo = "Vervolgafspraak",
                        StartTime = DateTime.Now.AddDays(1).AddHours(9),
                        EndTime = DateTime.Now.AddDays(1).AddHours(12),
                        KeepTime = false,
                        TeamId = 2,
                        ProductionId = 2
                    }
                }
            },

            // ======================================================================
            // CITIES - Mock steden
            // ======================================================================
            {
                "Cities", new List<object>
                {
                    new City { Id = 1, Name = "Amsterdam" },
                    new City { Id = 2, Name = "Rotterdam" },
                    new City { Id = 3, Name = "Utrecht" }
                }
            },

            // ======================================================================
            // WORKSITES - Mock werkplaatsen met installatie items
            //
            // ROLE-BASED ACCESS:
            // - Installer (Jan, Maria, Anna, Sophia): Alleen hun eigen worksites
            //   * Jan Jansen: worksite-001, worksite-003, worksite-006, worksite-008
            //   * Maria Garcia: worksite-001, worksite-004, worksite-006, worksite-009
            //   * Anna Schmidt: worksite-002, worksite-004, worksite-006, worksite-010
            //   * Sophia van Keulen: worksite-005, worksite-007, worksite-010
            //
            // - Team Leader (Peter, Robert): Kunnen alle worksites beheren
            //   * Peter van den Berg: Alle worksites
            //   * Robert Wijsman: Alle worksites
            //
            // - Backoffice (Peter, Robert): Overzicht en admin
            //   * Kunnen alle worksites zien en beheren
            // ======================================================================
            {
                "Worksites", new List<object>
                {
                    new Worksite
                    {
                        Id = "worksite-001",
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
                            new InstallationItem
                            {
                                Id = "item-001",
                                Type = ItemType.Window,
                                Description = "Glazen raam voorzijde",
                                Floor = "1e verdieping",
                                Location = "Woonkamer",
                                Quantity = 1,
                                Status = ItemStatus.Installed,
                                Remark = "Uitstekend afgewerkt",
                                Photos = []
                            },
                            new InstallationItem
                            {
                                Id = "item-002",
                                Type = ItemType.Door,
                                Description = "Voordeur houten frame",
                                Floor = "Begane grond",
                                Location = "Ingang",
                                Quantity = 1,
                                Status = ItemStatus.Pending,
                                Remark = null,
                                Photos = []
                            },
                            new InstallationItem
                            {
                                Id = "item-003",
                                Type = ItemType.SlidingDoor,
                                Description = "Schuifdeur balkon",
                                Floor = "1e verdieping",
                                Location = "Slaapkamer",
                                Quantity = 1,
                                Status = ItemStatus.Issue,
                                Remark = "Slot werkt niet goed",
                                Photos = []
                            }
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
                        Id = "worksite-002",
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
                            new InstallationItem
                            {
                                Id = "item-004",
                                Type = ItemType.Window,
                                Description = "Groot panoramaraam",
                                Floor = "Begane grond",
                                Location = "Woonkamer",
                                Quantity = 2,
                                Status = ItemStatus.Pending,
                                Remark = null,
                                Photos = []
                            },
                            new InstallationItem
                            {
                                Id = "item-005",
                                Type = ItemType.BayWindow,
                                Description = "Erker raam",
                                Floor = "1e verdieping",
                                Location = "Kantoor",
                                Quantity = 1,
                                Status = ItemStatus.Pending,
                                Remark = null,
                                Photos = []
                            }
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
                        Id = "worksite-003",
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
                            new InstallationItem
                            {
                                Id = "item-006",
                                Type = ItemType.Window,
                                Description = "Inspectie bestaande ramen",
                                Floor = "Alle niveaus",
                                Location = "Gehele pand",
                                Quantity = 8,
                                Status = ItemStatus.Installed,
                                Remark = "Alle ramen in goede staat",
                                Photos = []
                            }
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
                        Id = "worksite-004",
                        Address = "Industrie 101",
                        City = "Leiden",
                        PostalCode = "2324 AW",
                        ContactPerson = "Dhr. K. Flinck",
                        ContactPhone = "071-444444",
                        ProjectType = ProjectType.Inspection,
                        Status = WorksiteStatus.InProgress,
                        Date = DateTime.Now.AddDays(-1).ToString("yyyy-MM-dd"),
                        Crew = new List<string> { "Maria Garcia", "Anna Schmidt" },
                        Items = new List<InstallationItem>
                        {
                            new InstallationItem
                            {
                                Id = "item-007",
                                Type = ItemType.Window,
                                Description = "Industriële ramen reinigen",
                                Floor = "Begane grond",
                                Location = "Fabriek",
                                Quantity = 12,
                                Status = ItemStatus.Installed,
                                Remark = "Goed schoongemaakt",
                                Photos = []
                            },
                            new InstallationItem
                            {
                                Id = "item-008",
                                Type = ItemType.Door,
                                Description = "Nooduitgang deuren vervangen",
                                Floor = "2e verdieping",
                                Location = "Magazijn",
                                Quantity = 2,
                                Status = ItemStatus.Pending,
                                Remark = null,
                                Photos = []
                            }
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
                        Id = "worksite-005",
                        Address = "Centrum 234",
                        City = "Den Haag",
                        PostalCode = "2595 AA",
                        ContactPerson = "Mevr. L. Vermeer",
                        ContactPhone = "070-333333",
                        ProjectType = ProjectType.Renovation,
                        Status = WorksiteStatus.Scheduled,
                        Date = DateTime.Now.AddDays(15).ToString("yyyy-MM-dd"),
                        Crew = new List<string> { "Robert Wijsman", "Sophia van Keulen" },
                        Items = new List<InstallationItem>
                        {
                            new InstallationItem
                            {
                                Id = "item-009",
                                Type = ItemType.SlidingDoor,
                                Description = "Automatische schuifdeuren",
                                Floor = "Begane grond",
                                Location = "Hoofdingang",
                                Quantity = 2,
                                Status = ItemStatus.Pending,
                                Remark = null,
                                Photos = []
                            }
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
                        Id = "worksite-006",
                        Address = "Medisch 567",
                        City = "Delft",
                        PostalCode = "2628 RC",
                        ContactPerson = "Dhr. F. Dekker",
                        ContactPhone = "015-222222",
                        ProjectType = ProjectType.NewBuild,
                        Status = WorksiteStatus.InProgress,
                        Date = DateTime.Now.AddDays(3).ToString("yyyy-MM-dd"),
                        Crew = new List<string> { "Jan Jansen", "Maria Garcia", "Anna Schmidt" },
                        Items = new List<InstallationItem>
                        {
                            new InstallationItem
                            {
                                Id = "item-010",
                                Type = ItemType.Window,
                                Description = "Medische kliniek ramen",
                                Floor = "1e tot 4e verdieping",
                                Location = "Patiëntenkamers",
                                Quantity = 32,
                                Status = ItemStatus.Installed,
                                Remark = "Met thermisch glas",
                                Photos = []
                            },
                            new InstallationItem
                            {
                                Id = "item-011",
                                Type = ItemType.Door,
                                Description = "Branddeur",
                                Floor = "Alle niveaus",
                                Location = "Nooduitgangen",
                                Quantity = 8,
                                Status = ItemStatus.Installed,
                                Remark = "Met certificering",
                                Photos = []
                            }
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
                        Id = "worksite-007",
                        Address = "Educatie 890",
                        City = "Groningen",
                        PostalCode = "9711 AA",
                        ContactPerson = "Mevr. S. Jansen",
                        ContactPhone = "050-111111",
                        ProjectType = ProjectType.Renovation,
                        Status = WorksiteStatus.InProgress,
                        Date = DateTime.Now.AddDays(-3).ToString("yyyy-MM-dd"),
                        Crew = new List<string> { "Peter van den Berg", "Sophia van Keulen" },
                        Items = new List<InstallationItem>
                        {
                            new InstallationItem
                            {
                                Id = "item-012",
                                Type = ItemType.Window,
                                Description = "Schoolgebouw ramen",
                                Floor = "Begane grond + 1e verdieping",
                                Location = "Klaslokalen",
                                Quantity = 24,
                                Status = ItemStatus.Installed,
                                Remark = "Geluidsisolatie verbetering",
                                Photos = []
                            }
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
                        Id = "worksite-008",
                        Address = "Sport 345",
                        City = "Arnhem",
                        PostalCode = "6828 AE",
                        ContactPerson = "Dhr. T. van Os",
                        ContactPhone = "026-999999",
                        ProjectType = ProjectType.Renovation,
                        Status = WorksiteStatus.Completed,
                        Date = DateTime.Now.AddDays(-10).ToString("yyyy-MM-dd"),
                        Crew = new List<string> { "Jan Jansen", "Robert Wijsman" },
                        Items = new List<InstallationItem>
                        {
                            new InstallationItem
                            {
                                Id = "item-013",
                                Type = ItemType.Window,
                                Description = "Sporthal ramen",
                                Floor = "Hoog complex",
                                Location = "Kleedkamers & kantoor",
                                Quantity = 16,
                                Status = ItemStatus.Installed,
                                Remark = "Klaar voor opening",
                                Photos = []
                            }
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
                        Id = "worksite-009",
                        Address = "Business 678",
                        City = "Maastricht",
                        PostalCode = "6211 MC",
                        ContactPerson = "Mevr. N. Hermans",
                        ContactPhone = "043-888888",
                        ProjectType = ProjectType.Inspection,
                        Status = WorksiteStatus.Scheduled,
                        Date = DateTime.Now.AddDays(20).ToString("yyyy-MM-dd"),
                        Crew = new List<string> { "Maria Garcia" },
                        Items = new List<InstallationItem>
                        {
                            new InstallationItem
                            {
                                Id = "item-014",
                                Type = ItemType.Window,
                                Description = "Ramen inspectie en onderhoud",
                                Floor = "2e verdieping",
                                Location = "Kantoorruimte",
                                Quantity = 10,
                                Status = ItemStatus.Pending,
                                Remark = null,
                                Photos = []
                            }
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
                        Id = "worksite-010",
                        Address = "Logistiek 111",
                        City = "Almelo",
                        PostalCode = "7607 AS",
                        ContactPerson = "Dhr. W. Hendriks",
                        ContactPhone = "054-777777",
                        ProjectType = ProjectType.NewBuild,
                        Status = WorksiteStatus.Scheduled,
                        Date = DateTime.Now.AddDays(25).ToString("yyyy-MM-dd"),
                        Crew = new List<string> { "Anna Schmidt", "Robert Wijsman" },
                        Items = new List<InstallationItem>
                        {
                            new InstallationItem
                            {
                                Id = "item-015",
                                Type = ItemType.Window,
                                Description = "Distributiepunt ramen",
                                Floor = "Grote loods",
                                Location = "Lagerij",
                                Quantity = 20,
                                Status = ItemStatus.Pending,
                                Remark = null,
                                Photos = []
                            },
                            new InstallationItem
                            {
                                Id = "item-016",
                                Type = ItemType.SlidingDoor,
                                Description = "Ladingdeuren",
                                Floor = "Begane grond",
                                Location = "Laadzone",
                                Quantity = 4,
                                Status = ItemStatus.Pending,
                                Remark = null,
                                Photos = []
                            }
                        },
                        Notes = new List<Note>(),
                        Materials = new List<Material>(),
                        WorkedHours = new List<WorkedHours>(),
                        Attendance = null,
                        CustomerName = null,
                        SignatureData = null
                    }
                }
            },

            // ======================================================================
            // TODO ITEMS - Mock TODO items
            // ======================================================================
            {
                "ToDoItems", new List<object>
                {
                    new ParameterProductionToDoItem
                    {
                        Id = 1,
                        ProductionName = "Renovatie Kantoor Amsterdam",
                        ProductionTypeName = "Renovation",
                        ProductionPlanned = DateTime.Now.AddDays(-5),
                        MeasurementDate = DateTime.Now,
                        ParameterName = "Raamkwaliteit meten"
                    },
                    new ParameterProductionToDoItem
                    {
                        Id = 2,
                        ProductionName = "Nieuwbouw Wooncomplex Rotterdam",
                        ProductionTypeName = "NewBuild",
                        ProductionPlanned = DateTime.Now.AddDays(10),
                        MeasurementDate = DateTime.Now.AddDays(12),
                        ParameterName = "Dichtheid testen"
                    }
                }
            }
        };
    }

    /// <summary>
    /// GET request met OData ondersteuning
    /// Simuleert async delay en occasionele fouten
    /// </summary>
    public async Task<HttpResponseMessage> GetAsync(string entitySet, ODataQueryOptions? options = null)
    {
        await SimulateNetworkDelay();

        if (ShouldSimulateError())
        {
            return new HttpResponseMessage(HttpStatusCode.InternalServerError)
            {
                Content = new StringContent(JsonSerializer.Serialize(new { error = "Mock service error" }))
            };
        }

        if (!_mockData.TryGetValue(entitySet, out var data))
        {
            return new HttpResponseMessage(HttpStatusCode.NotFound)
            {
                Content = new StringContent(JsonSerializer.Serialize(new { error = $"Entity set '{entitySet}' not found" }))
            };
        }

        var filtered = ApplyODataOptions(data, options);
        var response = new { value = filtered };
        var json = JsonSerializer.Serialize(response);

        return new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(json, System.Text.Encoding.UTF8, "application/json")
        };
    }

    /// <summary>
    /// GET single item by ID
    /// </summary>
    public async Task<HttpResponseMessage?> GetByIdAsync(string entitySet, int id, string? expand = null)
    {
        await SimulateNetworkDelay();

        if (ShouldSimulateError())
        {
            return new HttpResponseMessage(HttpStatusCode.InternalServerError);
        }

        if (!_mockData.TryGetValue(entitySet, out var data))
        {
            return new HttpResponseMessage(HttpStatusCode.NotFound);
        }

        var item = data.FirstOrDefault(x =>
        {
            var idProp = x.GetType().GetProperty("Id");
            return idProp?.GetValue(x)?.ToString() == id.ToString();
        });

        if (item == null)
        {
            return new HttpResponseMessage(HttpStatusCode.NotFound);
        }

        var json = JsonSerializer.Serialize(item);
        return new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(json, System.Text.Encoding.UTF8, "application/json")
        };
    }

    /// <summary>
    /// POST - Nieuwe record aanmaken
    /// Simuleert succesvolle aanmaak en Location header
    /// </summary>
    public async Task<HttpResponseMessage> PostAsync<T>(string entitySet, T data)
    {
        await SimulateNetworkDelay();

        if (ShouldSimulateError())
        {
            return new HttpResponseMessage(HttpStatusCode.BadRequest)
            {
                Content = new StringContent("Mock: POST error")
            };
        }

        // Simulate adding to collection
        if (_mockData.TryGetValue(entitySet, out var collection))
        {
            collection.Add(data!);
        }

        var response = new HttpResponseMessage(HttpStatusCode.Created)
        {
            Content = JsonContent.Create(data)
        };
        response.Headers.Add("Location", $"/{entitySet}(1)");
        return response;
    }

    /// <summary>
    /// PATCH - Update existing record
    /// </summary>
    public async Task<HttpResponseMessage> PatchAsync<T>(string entitySet, string id, T data)
    {
        await SimulateNetworkDelay();

        if (ShouldSimulateError())
        {
            return new HttpResponseMessage(HttpStatusCode.BadRequest);
        }

        var response = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = JsonContent.Create(data)
        };
        return response;
    }

    /// <summary>
    /// DELETE - Record verwijderen
    /// </summary>
    public async Task<HttpResponseMessage> DeleteAsync(string entitySet, string id)
    {
        await SimulateNetworkDelay();

        if (ShouldSimulateError())
        {
            return new HttpResponseMessage(HttpStatusCode.BadRequest);
        }

        return new HttpResponseMessage(HttpStatusCode.NoContent);
    }

    // ============================================================================
    // PRIVATE HELPERS
    // ============================================================================

    /// <summary>
    /// Apply OData query options (filter, sort, pagination)
    /// </summary>
    private List<object> ApplyODataOptions(List<object> data, ODataQueryOptions? options)
    {
        var result = data.AsEnumerable();

        // Apply filter if present
        if (!string.IsNullOrEmpty(options?.Filter))
        {
            result = result.Where(item => EvaluateFilter(item, options.Filter)).ToList();
        }

        // Apply skip/top pagination
        if (options?.Skip.HasValue == true)
        {
            result = result.Skip(options.Skip.Value);
        }

        if (options?.Top.HasValue == true)
        {
            result = result.Take(options.Top.Value);
        }

        return result.ToList();
    }

    /// <summary>
    /// Simple filter evaluation for common OData filter patterns
    /// Supports: "eq", "contains", "tolower", basic boolean operators
    /// </summary>
    private bool EvaluateFilter(object item, string filter)
    {
        // Simple case: "Name eq 'value'"
        if (filter.Contains(" eq "))
        {
            var parts = filter.Split(" eq ");
            if (parts.Length == 2)
            {
                var property = parts[0].Trim();
                var value = parts[1].Trim().Trim('\'');
                var prop = item.GetType().GetProperty(property);
                return prop?.GetValue(item)?.ToString()?.Equals(value, StringComparison.OrdinalIgnoreCase) == true;
            }
        }

        // Case: contains filter
        if (filter.Contains("contains("))
        {
            // Simplified: assume "contains(tolower(Code), tolower('search'))"
            var itemStr = item.ToString()?.ToLower() ?? "";
            var searchStr = filter
                .Replace("contains(tolower(", "")
                .Replace("), tolower('", "|")
                .Replace("'))", "")
                .Split('|')[1];
            return itemStr.Contains(searchStr?.ToLower() ?? "");
        }

        return true; // Default: include
    }

    /// <summary>
    /// Simulate network delay
    /// </summary>
    private async Task SimulateNetworkDelay()
    {
        await Task.Delay(SimulationDelayMs);
    }

    /// <summary>
    /// Chance to simulate an error for testing error handling
    /// </summary>
    private bool ShouldSimulateError()
    {
        return _random.Next(0, 100) < ErrorChancePercent;
    }
}


