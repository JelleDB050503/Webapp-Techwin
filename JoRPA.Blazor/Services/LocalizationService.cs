namespace JoRPA.Blazor.Services;

/// <summary>
/// Service voor het beheren van meertalige stringbronnen
/// Ondersteunt Engels (en), Frans (fr) en Nederlands (nl)
/// </summary>
public class LocalizationService
{
    private string _currentLanguage = "en";
    /// <summary>
    /// Treedt op wanneer de huidden taal is gewijzigd
    /// </summary>
    public event Action? OnLanguageChanged;

    /// <summary>
    /// Haalt de huidden actieve taalcode op of stelt deze in (standaard: "en")
    /// Verhoogt OnLanguageChanged-event bij wijziging
    /// </summary>
    public string CurrentLanguage
    {
        get => _currentLanguage;
        set
        {
            // Controleer of de taal werkelijk is gewijzigd
            if (_currentLanguage != value)
            {
                _currentLanguage = value;
                // Waarschuw alle luisteraars (componenten) dat de taal is gewijzigd
                // Componenten kunnen zich nu opnieuw renderen met de nieuwe taal
                OnLanguageChanged?.Invoke();
            }
        }
    }

    /// <summary>
    /// Haalt een gelokaliseerde string op met behulp van de huidden taal
    /// </summary>
    /// <param name="key">De sleutel van de stringbron</param>
    /// <returns>De gelokaliseerde string, of de sleutel zelf als niet gevonden</returns>
    public string GetString(string key) => GetString(key, _currentLanguage);

    /// <summary>
    /// Haalt een gelokaliseerde string op voor een bepaalde taal
    /// </summary>
    /// <param name="key">De sleutel van de stringbron</param>
    /// <param name="language">De taalcode ("en", "fr" of "nl")</param>
    /// <returns>De gelokaliseerde string, of de sleutel zelf als niet gevonden</returns>
    public virtual string GetString(string key, string language) => (language, key) switch
    {
        // LOGIN PAGE - English
        // Gebruik pattern matching om snel de juiste vertaling te vinden
        // Format: (taalcode, sleutel) => geveinde string
        ("en", "Login.Title") => "JoRPA site registration",
        ("en", "Login.Subtitle") => "Construction Site Registration",
        ("en", "Login.SelectUser") => "Select user",
        ("en", "Login.EnterPin") => "Enter PIN",
        ("en", "Login.SignIn") => "Sign In",
        ("en", "Login.FirstTime") => "First Time Login",
        ("en", "Login.CreatePin") => "Create a 4-digit PIN for security",
        ("en", "Login.EnterNewPin") => "Enter your new PIN",
        ("en", "Login.ConfirmPin") => "Confirm your PIN",
        ("en", "Login.SetupComplete") => "Setup Complete",

        // LOGIN PAGE - French
        ("fr", "Login.Title") => "JoRPA inscription sur le site",
        ("fr", "Login.Subtitle") => "Inscription du Site de Construction",
        ("fr", "Login.SelectUser") => "Sélectionner l'utilisateur",
        ("fr", "Login.EnterPin") => "Entrer le PIN",
        ("fr", "Login.SignIn") => "Se Connecter",
        ("fr", "Login.FirstTime") => "Première Connexion",
        ("fr", "Login.CreatePin") => "Créer un PIN à 4 chiffres pour la sécurité",
        ("fr", "Login.EnterNewPin") => "Entrez votre nouveau PIN",
        ("fr", "Login.ConfirmPin") => "Confirmez votre PIN",
        ("fr", "Login.SetupComplete") => "Configuration Terminée",

        // LOGIN PAGE - Dutch
        ("nl", "Login.Title") => "JoRPA werfregistratie",
        ("nl", "Login.Subtitle") => "Registratie Werkplaats",
        ("nl", "Login.SelectUser") => "Selecteer gebruiker",
        ("nl", "Login.EnterPin") => "Voer PIN in",
        ("nl", "Login.SignIn") => "Inloggen",
        ("nl", "Login.FirstTime") => "Eerste Keer Inloggen",
        ("nl", "Login.CreatePin") => "Maak een 4-cijferige PIN voor beveiliging",
        ("nl", "Login.EnterNewPin") => "Voer uw nieuwe PIN in",
        ("nl", "Login.ConfirmPin") => "Bevestig uw PIN",
        ("nl", "Login.SetupComplete") => "Setup Voltooid",

        // COMMON - English
        ("en", "Common.Next") => "Next",
        ("en", "Common.Back") => "Back",
        ("en", "Common.Cancel") => "Cancel",

        // COMMON - French
        ("fr", "Common.Next") => "Suivant",
        ("fr", "Common.Back") => "Retour",
        ("fr", "Common.Cancel") => "Annuler",

        // COMMON - Dutch
        ("nl", "Common.Next") => "Volgende",
        ("nl", "Common.Back") => "Terug",
        ("nl", "Common.Cancel") => "Annuleren",

        // DASHBOARD - English
        ("en", "Dashboard.Title") => "My Worksites",
        ("en", "Dashboard.SearchPlaceholder") => "Search worksites, city, contact...",
        ("en", "Dashboard.Filter.Today") => "Today",
        ("en", "Dashboard.Filter.Tomorrow") => "Tomorrow",
        ("en", "Dashboard.Filter.Upcoming") => "Upcoming",
        ("en", "Dashboard.Filter.All") => "All",
        ("en", "Dashboard.NoResults") => "No worksites match this filter.",

        // DASHBOARD - French
        ("fr", "Dashboard.Title") => "Mes Chantiers",
        ("fr", "Dashboard.SearchPlaceholder") => "Rechercher chantiers, ville, contact...",
        ("fr", "Dashboard.Filter.Today") => "Aujourd'hui",
        ("fr", "Dashboard.Filter.Tomorrow") => "Demain",
        ("fr", "Dashboard.Filter.Upcoming") => "A venir",
        ("fr", "Dashboard.Filter.All") => "Tous",
        ("fr", "Dashboard.NoResults") => "Aucun chantier ne correspond à ce filtre.",

        // DASHBOARD - Dutch
        ("nl", "Dashboard.Title") => "Mijn Werkplaatsen",
        ("nl", "Dashboard.SearchPlaceholder") => "Zoek werkplaatsen, stad, contact...",
        ("nl", "Dashboard.Filter.Today") => "Vandaag",
        ("nl", "Dashboard.Filter.Tomorrow") => "Morgen",
        ("nl", "Dashboard.Filter.Upcoming") => "Aankomend",
        ("nl", "Dashboard.Filter.All") => "Alles",
        ("nl", "Dashboard.NoResults") => "Geen werkplaatsen voldoen aan dit filter.",

        // WORKSITE DETAIL - English
        ("en", "Worksite.NotFound") => "Worksite not found.",
        ("en", "Worksite.Back") => "Back",
        ("en", "Worksite.StartWork") => "Start Work",
        ("en", "Worksite.Items") => "Items",
        ("en", "Worksite.Notes") => "Notes",
        ("en", "Worksite.Materials") => "Materials",
        ("en", "Worksite.FollowUp") => "Follow-up",
        ("en", "Worksite.AddNote") => "Add a note...",
        ("en", "Worksite.FollowUpAction") => "Follow-up action",
        ("en", "Worksite.AssignTo") => "Assign to...",
        ("en", "Worksite.TeamLeader") => "Team Leader",
        ("en", "Worksite.Backoffice") => "Backoffice",
        ("en", "Worksite.ProjectManager") => "Project Manager",
        ("en", "Worksite.SaveNote") => "Save Note",
        ("en", "Worksite.SelectArticle") => "Select article",
        ("en", "Worksite.AddMaterial") => "Add Material",
        ("en", "Worksite.WorkedHours") => "Worked Hours",
        ("en", "Worksite.AddWorkedHours") => "Add Worked Hours",
        ("en", "Worksite.Worker") => "Worker",
        ("en", "Worksite.Hours") => "Hours",
        ("en", "Worksite.Role") => "Role",
        ("en", "Worksite.Description") => "Description",
        ("en", "Worksite.Attendance") => "Attendance",
        ("en", "Worksite.ArrivalTime") => "Arrival Time",
        ("en", "Worksite.DepartureTime") => "Departure Time",
        ("en", "Worksite.SetArrival") => "Register Arrival",
        ("en", "Worksite.SetDeparture") => "Register Departure",
        ("en", "Worksite.NotArrived") => "Not arrived yet",
        ("en", "Worksite.NotDeparted") => "Still on site",

        // WORKSITE DETAIL - French
        ("fr", "Worksite.NotFound") => "Chantier non trouvé.",
        ("fr", "Worksite.Back") => "Retour",
        ("fr", "Worksite.StartWork") => "Commencer le Travail",
        ("fr", "Worksite.Items") => "Articles",
        ("fr", "Worksite.Notes") => "Notes",
        ("fr", "Worksite.Materials") => "Matériaux",
        ("fr", "Worksite.FollowUp") => "Suivi",
        ("fr", "Worksite.AddNote") => "Ajouter une note...",
        ("fr", "Worksite.FollowUpAction") => "Action de suivi",
        ("fr", "Worksite.AssignTo") => "Assigner à...",
        ("fr", "Worksite.TeamLeader") => "Chef d'Équipe",
        ("fr", "Worksite.Backoffice") => "Bureau",
        ("fr", "Worksite.ProjectManager") => "Responsable de Projet",
        ("fr", "Worksite.SaveNote") => "Enregistrer la Note",
        ("fr", "Worksite.SelectArticle") => "Sélectionner l'article",
        ("fr", "Worksite.AddMaterial") => "Ajouter Matériau",
        ("fr", "Worksite.WorkedHours") => "Heures de Travail",
        ("fr", "Worksite.AddWorkedHours") => "Ajouter Heures de Travail",
        ("fr", "Worksite.Worker") => "Travailleur",
        ("fr", "Worksite.Hours") => "Heures",
        ("fr", "Worksite.Role") => "Rôle",
        ("fr", "Worksite.Description") => "Description",
        ("fr", "Worksite.Attendance") => "Présence",
        ("fr", "Worksite.ArrivalTime") => "Heure d'Arrivée",
        ("fr", "Worksite.DepartureTime") => "Heure de Départ",
        ("fr", "Worksite.SetArrival") => "Enregistrer Arrivée",
        ("fr", "Worksite.SetDeparture") => "Enregistrer Départ",
        ("fr", "Worksite.NotArrived") => "Pas encore arrivé",
        ("fr", "Worksite.NotDeparted") => "Toujours sur site",

        // WORKSITE DETAIL - Dutch
        ("nl", "Worksite.NotFound") => "Werkplaats niet gevonden.",
        ("nl", "Worksite.Back") => "Terug",
        ("nl", "Worksite.StartWork") => "Werk Starten",
        ("nl", "Worksite.Items") => "Artikelen",
        ("nl", "Worksite.Notes") => "Notities",
        ("nl", "Worksite.Materials") => "Materialen",
        ("nl", "Worksite.FollowUp") => "Vervolgacties",
        ("nl", "Worksite.AddNote") => "Een notitie toevoegen...",
        ("nl", "Worksite.FollowUpAction") => "Vervolgactie",
        ("nl", "Worksite.AssignTo") => "Toewijzen aan...",
        ("nl", "Worksite.TeamLeader") => "Teamleider",
        ("nl", "Worksite.Backoffice") => "Kantoor",
        ("nl", "Worksite.ProjectManager") => "Projectmanager",
        ("nl", "Worksite.SaveNote") => "Notitie opslaan",
        ("nl", "Worksite.SelectArticle") => "Artikel selecteren",
        ("nl", "Worksite.AddMaterial") => "Materiaal toevoegen",
        ("nl", "Worksite.WorkedHours") => "Gewerkte Uren",
        ("nl", "Worksite.AddWorkedHours") => "Gewerkte Uren Toevoegen",
        ("nl", "Worksite.Worker") => "Werknemer",
        ("nl", "Worksite.Hours") => "Uren",
        ("nl", "Worksite.Role") => "Rol",
        ("nl", "Worksite.Description") => "Beschrijving",
        ("nl", "Worksite.Attendance") => "Aanwezigheid",
        ("nl", "Worksite.ArrivalTime") => "Aankomsttijd",
        ("nl", "Worksite.DepartureTime") => "Vertrektijd",
        ("nl", "Worksite.SetArrival") => "Aankomst Registreren",
        ("nl", "Worksite.SetDeparture") => "Vertrek Registreren",
        ("nl", "Worksite.NotArrived") => "Nog niet aangekomen",
        ("nl", "Worksite.NotDeparted") => "Nog op de werf",

        // WORKSITE FILTERS & SORTING - English
        ("en", "Worksite.FilterByFloor") => "Filter by Floor",
        ("en", "Worksite.AllFloors") => "All Floors",
        ("en", "Worksite.FilterByType") => "Filter by Type",
        ("en", "Worksite.AllTypes") => "All Types",
        ("en", "Worksite.FilterByStatus") => "Filter by Status",
        ("en", "Worksite.AllStatus") => "All Status",
        ("en", "Worksite.Sort") => "Sort by",
        ("en", "Worksite.SortByFloor") => "Floor",
        ("en", "Worksite.SortByType") => "Type",
        ("en", "Worksite.SortByStatus") => "Status",
        ("en", "Worksite.SortByLocation") => "Location",

        // WORKSITE FILTERS & SORTING - French
        ("fr", "Worksite.FilterByFloor") => "Filtrer par Étage",
        ("fr", "Worksite.AllFloors") => "Tous les Étages",
        ("fr", "Worksite.FilterByType") => "Filtrer par Type",
        ("fr", "Worksite.AllTypes") => "Tous les Types",
        ("fr", "Worksite.FilterByStatus") => "Filtrer par Statut",
        ("fr", "Worksite.AllStatus") => "Tous les Statuts",
        ("fr", "Worksite.Sort") => "Trier par",
        ("fr", "Worksite.SortByFloor") => "Étage",
        ("fr", "Worksite.SortByType") => "Type",
        ("fr", "Worksite.SortByStatus") => "Statut",
        ("fr", "Worksite.SortByLocation") => "Localisation",

        // WORKSITE FILTERS & SORTING - Dutch
        ("nl", "Worksite.FilterByFloor") => "Filteren op Verdieping",
        ("nl", "Worksite.AllFloors") => "Alle Verdiepingen",
        ("nl", "Worksite.FilterByType") => "Filteren op Type",
        ("nl", "Worksite.AllTypes") => "Alle Types",
        ("nl", "Worksite.FilterByStatus") => "Filteren op Status",
        ("nl", "Worksite.AllStatus") => "Alle Statussen",
        ("nl", "Worksite.Sort") => "Sorteren op",
        ("nl", "Worksite.SortByFloor") => "Verdieping",
        ("nl", "Worksite.SortByType") => "Type",
        ("nl", "Worksite.SortByStatus") => "Status",
        ("nl", "Worksite.SortByLocation") => "Locatie",

        // ROLE SELECTION - English
        ("en", "Role.Title") => "Select your role",
        ("en", "Role.Installer") => "Installer",
        ("en", "Role.TeamLeader") => "Team Leader",
        ("en", "Role.Backoffice") => "Backoffice",
        ("en", "Role.BackToLogin") => "Back to login",
        ("en", "Layout.Logout") => "Logout",

        // ROLE SELECTION - French
        ("fr", "Role.Title") => "Sélectionnez votre rôle",
        ("fr", "Role.Installer") => "Installateur",
        ("fr", "Role.TeamLeader") => "Chef d'Équipe",
        ("fr", "Role.Backoffice") => "Bureau",
        ("fr", "Role.BackToLogin") => "Retour à la connexion",
        ("fr", "Layout.Logout") => "Déconnexion",

        // ROLE SELECTION - Dutch
        ("nl", "Role.Title") => "Selecteer uw rol",
        ("nl", "Role.Installer") => "Installeerder",
        ("nl", "Role.TeamLeader") => "Teamleider",
        ("nl", "Role.Backoffice") => "Kantoor",
        ("nl", "Role.BackToLogin") => "Terug naar inloggen",
        ("nl", "Layout.Logout") => "Uitloggen",

        // SIGNATURE PAGE - English
        ("en", "Signature.Title") => "Work Completion & Sign-off",
        ("en", "Signature.Certificate") => "Work Completion Certificate",
        ("en", "Signature.Subtitle") => "This confirms that all installation work has been completed according to specifications.",
        ("en", "Signature.Back") => "Back",
        ("en", "Signature.Summary") => "Work Summary",
        ("en", "Signature.Location") => "Location",
        ("en", "Signature.Date") => "Completed Date",
        ("en", "Signature.Items") => "Items Installed",
        ("en", "Signature.Materials") => "Materials Used",
        ("en", "Signature.Checklist") => "Installed Items",
        ("en", "Signature.CustomerInfo") => "Customer Information",
        ("en", "Signature.FullName") => "Full Name",
        ("en", "Signature.Acceptance") => "I confirm that all work has been completed satisfactorily and accept the installation.",
        ("en", "Signature.Accept2Confirm") => "I accept the completed work and sign below",
        ("en", "Signature.SignatureTitle") => "Digital Signature",
        ("en", "Signature.SignBelow") => "Please sign below to confirm acceptance",
        ("en", "Signature.ClearSig") => "Clear Signature",
        ("en", "Signature.Accept") => "Accept & Complete Work",

        // SIGNATURE PAGE - French
        ("fr", "Signature.Title") => "Achèvement et Fermeture du Travail",
        ("fr", "Signature.Certificate") => "Certificat d'Achèvement des Travaux",
        ("fr", "Signature.Subtitle") => "Ceci confirme que tous les travaux d'installation ont été complétés selon les spécifications.",
        ("fr", "Signature.Back") => "Retour",
        ("fr", "Signature.Summary") => "Résumé des Travaux",
        ("fr", "Signature.Location") => "Localisation",
        ("fr", "Signature.Date") => "Date d'achèvement",
        ("fr", "Signature.Items") => "Articles Installés",
        ("fr", "Signature.Materials") => "Matériaux Utilisés",
        ("fr", "Signature.Checklist") => "Articles Installés",
        ("fr", "Signature.CustomerInfo") => "Informations Client",
        ("fr", "Signature.FullName") => "Nom Complet",
        ("fr", "Signature.Acceptance") => "Je confirme que tous les travaux ont été complétés de manière satisfaisante et j'accepte l'installation.",
        ("fr", "Signature.Accept2Confirm") => "J'accepte le travail réalisé et je signe ci-dessous",
        ("fr", "Signature.SignatureTitle") => "Signature Numérique",
        ("fr", "Signature.SignBelow") => "Veuillez signer ci-dessous pour confirmer l'acceptation",
        ("fr", "Signature.ClearSig") => "Effacer la Signature",
        ("fr", "Signature.Accept") => "Accepter et Terminer le Travail",

        // SIGNATURE PAGE - Dutch
        ("nl", "Signature.Title") => "Werkafronding & Ondertekening",
        ("nl", "Signature.Certificate") => "Certificaat van Werkafronding",
        ("nl", "Signature.Subtitle") => "Dit bevestigt dat al het installatiewerk volgens specificaties is voltooid.",
        ("nl", "Signature.Back") => "Terug",
        ("nl", "Signature.Summary") => "Werksamenvattting",
        ("nl", "Signature.Location") => "Locatie",
        ("nl", "Signature.Date") => "Afronding Datum",
        ("nl", "Signature.Items") => "Geïnstalleerde Artikelen",
        ("nl", "Signature.Materials") => "Gebruikte Materialen",
        ("nl", "Signature.Checklist") => "Geïnstalleerde Artikelen",
        ("nl", "Signature.CustomerInfo") => "Klantgegevens",
        ("nl", "Signature.FullName") => "Volledige Naam",
        ("nl", "Signature.Acceptance") => "Ik bevestig dat al het werk naar tevredenheid is voltooid en ik accepteer de installatie.",
        ("nl", "Signature.Accept2Confirm") => "Ik accepteer het voltooide werk en teken hieronder",
        ("nl", "Signature.SignatureTitle") => "Digitale Handtekening",
        ("nl", "Signature.SignBelow") => "Onderteken hieronder om acceptatie te bevestigen",
        ("nl", "Signature.ClearSig") => "Ondertekening Wissen",
        ("nl", "Signature.Accept") => "Accepteren & Werk Voltooien",

        // NOTIFICATIONS - English
        ("en", "Notify.IncorrectPin") => "Incorrect PIN. Please try again.",
        ("en", "Notify.CheckPin") => "Enter your 4-digit PIN.",
        ("en", "Notify.MaxDigits") => "PIN is 4 digits maximum.",
        ("en", "Notify.SelectUser") => "Please select a user.",
        ("en", "Notify.Welcome") => "Welcome, {0}!",
        ("en", "Notify.PhotoCaptured") => "Photo captured! ({0} total)",
        ("en", "Notify.PhotoDeleted") => "Photo deleted",
        ("en", "Notify.RegisterSaved") => "Registration saved successfully!",
        ("en", "Notify.RoleSet") => "Role set to {0}",
        ("en", "Notify.SignatureSaved") => "Signature saved successfully!",
        ("en", "Notify.SignedOff") => "Work signed off by {0}!",
        ("en", "Notify.UserSelected") => "Selected {0}",
        ("en", "Notify.WorkStarted") => "Work started",
        ("en", "Notify.LoggedOut") => "You have been logged out.",

        // NOTIFICATIONS - French
        ("fr", "Notify.IncorrectPin") => "PIN incorrect. Veuillez réessayer.",
        ("fr", "Notify.CheckPin") => "Entrez votre PIN à 4 chiffres.",
        ("fr", "Notify.MaxDigits") => "Le PIN est maximum 4 chiffres.",
        ("fr", "Notify.SelectUser") => "Veuillez sélectionner un utilisateur.",
        ("fr", "Notify.Welcome") => "Bienvenue, {0}!",
        ("fr", "Notify.PhotoCaptured") => "Photo capturée! ({0} total)",
        ("fr", "Notify.PhotoDeleted") => "Photo supprimée",
        ("fr", "Notify.RegisterSaved") => "Inscription enregistrée avec succès!",
        ("fr", "Notify.RoleSet") => "Rôle défini sur {0}",
        ("fr", "Notify.SignatureSaved") => "Signature enregistrée avec succès!",
        ("fr", "Notify.SignedOff") => "Travail signé par {0}!",
        ("fr", "Notify.UserSelected") => "{0} sélectionné",
        ("fr", "Notify.WorkStarted") => "Travail commencé",
        ("fr", "Notify.LoggedOut") => "Vous avez été déconnecté.",

        // NOTIFICATIONS - Dutch
        ("nl", "Notify.IncorrectPin") => "Onjuiste PIN. Probeer opnieuw.",
        ("nl", "Notify.CheckPin") => "Voer uw 4-cijferige PIN in.",
        ("nl", "Notify.MaxDigits") => "PIN is maximaal 4 cijfers.",
        ("nl", "Notify.SelectUser") => "Selecteer een gebruiker.",
        ("nl", "Notify.Welcome") => "Welkom, {0}!",
        ("nl", "Notify.PhotoCaptured") => "Foto opgenomen! ({0} totaal)",
        ("nl", "Notify.PhotoDeleted") => "Foto verwijderd",
        ("nl", "Notify.RegisterSaved") => "Registratie succesvol opgeslagen!",
        ("nl", "Notify.RoleSet") => "Rol ingesteld op {0}",
        ("nl", "Notify.SignatureSaved") => "Ondertekening succesvol opgeslagen!",
        ("nl", "Notify.SignedOff") => "Werk ondertekend door {0}!",
        ("nl", "Notify.UserSelected") => "{0} geselecteerd",
        ("nl", "Notify.WorkStarted") => "Werk gestart",
        ("nl", "Notify.LoggedOut") => "U bent uitgelogd.",

        // CAMERA COMPONENT - English
        ("en", "Camera.TakePhoto") => "Take Photo",
        ("en", "Camera.ChooseGallery") => "Choose from Gallery",
        ("en", "Camera.Capture") => "Capture",
        ("en", "Camera.Cancel") => "Cancel",
        ("en", "Camera.UsePhoto") => "Use This Photo",
        ("en", "Camera.Retake") => "Retake",

        // CAMERA COMPONENT - French
        ("fr", "Camera.TakePhoto") => "Prendre une Photo",
        ("fr", "Camera.ChooseGallery") => "Choisir de la Galerie",
        ("fr", "Camera.Capture") => "Capturer",
        ("fr", "Camera.Cancel") => "Annuler",
        ("fr", "Camera.UsePhoto") => "Utiliser cette Photo",
        ("fr", "Camera.Retake") => "Reprendre",

        // CAMERA COMPONENT - Dutch
        ("nl", "Camera.TakePhoto") => "Foto Maken",
        ("nl", "Camera.ChooseGallery") => "Kiezen uit Galerie",
        ("nl", "Camera.Capture") => "Opnamen",
        ("nl", "Camera.Cancel") => "Annuleren",
        ("nl", "Camera.UsePhoto") => "Deze Foto Gebruiken",
        ("nl", "Camera.Retake") => "Opnieuw Proberen",

        // ERROR MESSAGES - English
        ("en", "Error.Title") => "Error",
        ("en", "Error.Generic") => "An error occurred. Please try again.",
        ("en", "Error.NotFound") => "The requested page or resource was not found.",
        ("en", "Error.Unauthorized") => "You are not authorized to access this resource.",
        ("en", "Error.Forbidden") => "You do not have permission to access this resource.",
        ("en", "Error.ServerError") => "A server error occurred. Please try again later.",
        ("en", "Error.Timeout") => "The request timed out. Please check your connection.",
        ("en", "Error.Offline") => "You appear to be offline. Some features may not work.",
        ("en", "Error.OfflineWorking") => "Working offline - changes will sync when connection restored",
        ("en", "Error.ValidationError") => "Please check the form for errors.",
        ("en", "Error.InvalidInput") => "Invalid input provided.",
        ("en", "Error.NetworkError") => "Network connection failed. Please check your internet.",
        ("en", "Error.ApiError") => "API Error: {0}",
        ("en", "Error.PinMismatch") => "PINs do not match. Please try again.",
        ("en", "Error.PinRequired") => "PIN is required.",
        ("en", "Error.PinInvalid") => "PIN must be 4 digits.",
        ("en", "Error.PinIncorrect") => "Incorrect PIN. Please try again.",
        ("en", "Error.PinLocked") => "Too many failed attempts. Try again later.",
        ("en", "Error.RoleRequired") => "Role selection is required.",
        ("en", "Error.UserNotSelected") => "Please select a user.",
        ("en", "Error.WorksiteNotFound") => "Worksite not found.",
        ("en", "Error.ItemNotFound") => "Item not found.",
        ("en", "Error.NoteNotSaved") => "Note could not be saved.",
        ("en", "Error.PhotoUploadFailed") => "Photo upload failed.",
        ("en", "Error.FormSaveFailed") => "Form could not be saved.",
        ("en", "Error.LoadingFailed") => "Failed to load data.",
        ("en", "Error.DeletionFailed") => "Could not delete the item.",
        ("en", "Error.RetryButton") => "Retry",
        ("en", "Error.GoHome") => "Go Home",
        ("en", "Error.GoBack") => "Go Back",
        ("en", "Error.ContactSupport") => "Contact Support",

        // ERROR MESSAGES - French
        ("fr", "Error.Title") => "Erreur",
        ("fr", "Error.Generic") => "Une erreur s'est produite. Veuillez réessayer.",
        ("fr", "Error.NotFound") => "La page ou la ressource demandée n'a pas été trouvée.",
        ("fr", "Error.Unauthorized") => "Vous n'êtes pas autorisé à accéder à cette ressource.",
        ("fr", "Error.Forbidden") => "Vous n'avez pas la permission d'accéder à cette ressource.",
        ("fr", "Error.ServerError") => "Une erreur serveur s'est produite. Veuillez réessayer plus tard.",
        ("fr", "Error.Timeout") => "La demande a expiré. Veuillez vérifier votre connexion.",
        ("fr", "Error.Offline") => "Vous semblez être hors ligne. Certaines fonctionnalités peuvent ne pas fonctionner.",
        ("fr", "Error.OfflineWorking") => "Travail hors ligne - les modifications seront synchronisées lorsque la connexion sera restaurée",
        ("fr", "Error.ValidationError") => "Veuillez vérifier le formulaire pour les erreurs.",
        ("fr", "Error.InvalidInput") => "Entrée invalide fournie.",
        ("fr", "Error.NetworkError") => "La connexion réseau a échoué. Veuillez vérifier votre Internet.",
        ("fr", "Error.ApiError") => "Erreur API : {0}",
        ("fr", "Error.PinMismatch") => "Les PIN ne correspondent pas. Veuillez réessayer.",
        ("fr", "Error.PinRequired") => "Le PIN est obligatoire.",
        ("fr", "Error.PinInvalid") => "Le PIN doit être 4 chiffres.",
        ("fr", "Error.PinIncorrect") => "PIN incorrect. Veuillez réessayer.",
        ("fr", "Error.PinLocked") => "Trop de tentatives échouées. Réessayez plus tard.",
        ("fr", "Error.RoleRequired") => "La sélection des rôles est obligatoire.",
        ("fr", "Error.UserNotSelected") => "Veuillez sélectionner un utilisateur.",
        ("fr", "Error.WorksiteNotFound") => "Chantier non trouvé.",
        ("fr", "Error.ItemNotFound") => "Article non trouvé.",
        ("fr", "Error.NoteNotSaved") => "La note n'a pas pu être enregistrée.",
        ("fr", "Error.PhotoUploadFailed") => "Le téléchargement de la photo a échoué.",
        ("fr", "Error.FormSaveFailed") => "Le formulaire n'a pas pu être enregistré.",
        ("fr", "Error.LoadingFailed") => "Impossible de charger les données.",
        ("fr", "Error.DeletionFailed") => "Impossible de supprimer l'élément.",
        ("fr", "Error.RetryButton") => "Réessayer",
        ("fr", "Error.GoHome") => "Aller à l'accueil",
        ("fr", "Error.GoBack") => "Retour",
        ("fr", "Error.ContactSupport") => "Contacter le support",

        // ERROR MESSAGES - Dutch
        ("nl", "Error.Title") => "Fout",
        ("nl", "Error.Generic") => "Er is een fout opgetreden. Probeer opnieuw.",
        ("nl", "Error.NotFound") => "De aangevraagde pagina of resource is niet gevonden.",
        ("nl", "Error.Unauthorized") => "U bent niet geautoriseerd om deze resource te openen.",
        ("nl", "Error.Forbidden") => "U hebt geen machtiging om deze resource te openen.",
        ("nl", "Error.ServerError") => "Er is een serverfout opgetreden. Probeer later opnieuw.",
        ("nl", "Error.Timeout") => "Het verzoek is verlopen. Controleer uw verbinding.",
        ("nl", "Error.Offline") => "U bent offline. Sommige functies werken mogelijk niet.",
        ("nl", "Error.OfflineWorking") => "Offline werken - wijzigingen worden gesynchroniseerd wanneer de verbinding is hersteld",
        ("nl", "Error.ValidationError") => "Controleer het formulier op fouten.",
        ("nl", "Error.InvalidInput") => "Ongeldige invoer opgegeven.",
        ("nl", "Error.NetworkError") => "Netwerkverbinding mislukt. Controleer uw internet.",
        ("nl", "Error.ApiError") => "API-fout: {0}",
        ("nl", "Error.PinMismatch") => "PIN's komen niet overeen. Probeer opnieuw.",
        ("nl", "Error.PinRequired") => "PIN is vereist.",
        ("nl", "Error.PinInvalid") => "PIN moet 4 cijfers zijn.",
        ("nl", "Error.PinIncorrect") => "Onjuiste PIN. Probeer opnieuw.",
        ("nl", "Error.PinLocked") => "Te veel mislukte pogingen. Probeer later.",
        ("nl", "Error.RoleRequired") => "Rolselectie is vereist.",
        ("nl", "Error.UserNotSelected") => "Selecteer een gebruiker.",
        ("nl", "Error.WorksiteNotFound") => "Werkplaats niet gevonden.",
        ("nl", "Error.ItemNotFound") => "Artikel niet gevonden.",
        ("nl", "Error.NoteNotSaved") => "Notitie kon niet worden opgeslagen.",
        ("nl", "Error.PhotoUploadFailed") => "Foto upload mislukt.",
        ("nl", "Error.FormSaveFailed") => "Formulier kon niet worden opgeslagen.",
        ("nl", "Error.LoadingFailed") => "Gegevens konden niet worden geladen.",
        ("nl", "Error.DeletionFailed") => "Item kon niet worden verwijderd.",
        ("nl", "Error.RetryButton") => "Opnieuw proberen",
        ("nl", "Error.GoHome") => "Ga naar startpagina",
        ("nl", "Error.GoBack") => "Terug",
        ("nl", "Error.ContactSupport") => "Neem contact op met ondersteuning",

        // OFFLINE PAGE - English
        ("en", "Offline.Description") => "You are currently offline. Your work will be saved locally and synced when you reconnect.",
        ("en", "Offline.Status") => "Checking connection...",
        ("en", "Offline.ContinueWork") => "Continue Working",
        ("en", "Offline.Tips") => "Offline Mode Tips",
        ("en", "Offline.Tip1") => "All changes are saved locally",
        ("en", "Offline.Tip2") => "Data will sync automatically when online",
        ("en", "Offline.Tip3") => "Avoid closing the app during offline work",

        // OFFLINE PAGE - French
        ("fr", "Offline.Description") => "Vous êtes actuellement hors ligne. Votre travail sera enregistré localement et synchronisé lorsque vous vous reconnecterez.",
        ("fr", "Offline.Status") => "Vérification de la connexion...",
        ("fr", "Offline.ContinueWork") => "Continuer le Travail",
        ("fr", "Offline.Tips") => "Conseils Mode Hors Ligne",
        ("fr", "Offline.Tip1") => "Tous les changements sont enregistrés localement",
        ("fr", "Offline.Tip2") => "Les données se synchroniseront automatiquement en ligne",
        ("fr", "Offline.Tip3") => "Évitez de fermer l'application pendant le travail hors ligne",

        // OFFLINE PAGE - Dutch
        ("nl", "Offline.Description") => "U bent momenteel offline. Uw werk wordt lokaal opgeslagen en gesynchroniseerd wanneer u opnieuw verbinding hebt.",
        ("nl", "Offline.Status") => "Verbinding controleren...",
        ("nl", "Offline.ContinueWork") => "Doorgaan met Werken",
        ("nl", "Offline.Tips") => "Tips voor Offlinemodus",
        ("nl", "Offline.Tip1") => "Alle wijzigingen worden lokaal opgeslagen",
        ("nl", "Offline.Tip2") => "Gegevens worden automatisch gesynchroniseerd wanneer online",
        ("nl", "Offline.Tip3") => "Vermijd het sluiten van de app tijdens offline werk",

        // NOT FOUND PAGE - English
        ("en", "NotFound.Description") => "The page you are looking for does not exist or has been moved.",

        // NOT FOUND PAGE - French
        ("fr", "NotFound.Description") => "La page que vous cherchez n'existe pas ou a été déplacée.",

        // NOT FOUND PAGE - Dutch
        ("nl", "NotFound.Description") => "De pagina die u zoekt, bestaat niet of is verplaatst.",

        // SERVER ERROR PAGE - English
        ("en", "ServerError.Description") => "An unexpected server error occurred. Our team has been notified.",
        ("en", "ServerError.TryAgain") => "Please try again in a few moments.",
        ("en", "ServerError.Support") => "If the problem persists, please contact support:",

        // SERVER ERROR PAGE - French
        ("fr", "ServerError.Description") => "Une erreur serveur inattendue s'est produite. Notre équipe a été notifiée.",
        ("fr", "ServerError.TryAgain") => "Veuillez réessayer dans quelques instants.",
        ("fr", "ServerError.Support") => "Si le problème persiste, veuillez contacter le support :",

        // SERVER ERROR PAGE - Dutch
        ("nl", "ServerError.Description") => "Er is een onverwachte serverfout opgetreden. Ons team is geïnformeerd.",
        ("nl", "ServerError.TryAgain") => "Probeer het over enkele ogenblikken opnieuw.",
        ("nl", "ServerError.Support") => "Als het probleem aanhoudt, neem contact op met ondersteuning:",

        // COMMON ERROR LABELS
        ("en", "Common.Details") => "Details",
        ("en", "Common.Close") => "Close",
        ("fr", "Common.Details") => "Détails",
        ("fr", "Common.Close") => "Fermer",
        ("nl", "Common.Details") => "Details",
        ("nl", "Common.Close") => "Sluiten",


        ("en", "ItemReg.NotFound") => "Item not found.",
        ("en", "ItemReg.Status") => "Status",
        ("en", "ItemReg.Floor") => "Floor",
        ("en", "ItemReg.Remark") => "Remark",
        ("en", "ItemReg.Photos") => "Photos",
        ("en", "ItemReg.PhotoCount") => "photo(s)",
        ("en", "ItemReg.Save") => "Save Registration",

        // ITEM REGISTRATION - French
        ("fr", "ItemReg.NotFound") => "Article non trouvé.",
        ("fr", "ItemReg.Status") => "Statut",
        ("fr", "ItemReg.Floor") => "Étage",
        ("fr", "ItemReg.Remark") => "Remarque",
        ("fr", "ItemReg.Photos") => "Photos",
        ("fr", "ItemReg.PhotoCount") => "photo(s)",
        ("fr", "ItemReg.Save") => "Enregistrer l'Article",

        // ITEM REGISTRATION - Dutch
        ("nl", "ItemReg.NotFound") => "Artikel niet gevonden.",
        ("nl", "ItemReg.Status") => "Status",
        ("nl", "ItemReg.Floor") => "Verdieping",
        ("nl", "ItemReg.Remark") => "Opmerking",
        ("nl", "ItemReg.Photos") => "Foto's",
        ("nl", "ItemReg.PhotoCount") => "foto('s)",
        ("nl", "ItemReg.Save") => "Artikel Opslaan",
        ("en", "Report.Title") => "Work Completion Report",
        ("en", "Report.Done") => "Done",
        ("en", "Report.ItemsInstalled") => "Items Installed",
        ("en", "Report.TotalCost") => "Total Cost",
        ("en", "Report.IssuesReported") => "Issues Reported",
        ("en", "Report.CustomerSigned") => "Customer Signed",
        ("en", "Report.Yes") => "Yes",
        ("en", "Report.No") => "No",

        // REPORT PAGE - French
        ("fr", "Report.Title") => "Rapport d'Achèvement des Travaux",
        ("fr", "Report.Done") => "Terminé",
        ("fr", "Report.ItemsInstalled") => "Articles Installés",
        ("fr", "Report.TotalCost") => "Coût Total",
        ("fr", "Report.IssuesReported") => "Problèmes Signalés",
        ("fr", "Report.CustomerSigned") => "Client Signé",
        ("fr", "Report.Yes") => "Oui",
        ("fr", "Report.No") => "Non",

        // REPORT PAGE - Dutch
        ("nl", "Report.Title") => "Werkafronding Rapport",
        ("nl", "Report.Done") => "Klaar",
        ("nl", "Report.ItemsInstalled") => "Geïnstalleerde Artikelen",
        ("nl", "Report.TotalCost") => "Totale Kosten",
        ("nl", "Report.IssuesReported") => "Gerapporteerde Problemen",
        ("nl", "Report.CustomerSigned") => "Klant Ondertekend",
        ("nl", "Report.Yes") => "Ja",
        ("nl", "Report.No") => "Nee",

        // LOADING MESSAGES - English
        ("en", "Loading.Dashboard") => "Loading worksites... ⏳",
        ("en", "Loading.WorksiteDetails") => "Loading worksite details... ⏳",
        ("en", "Loading.ItemData") => "Loading item data... ⏳",

        // LOADING MESSAGES - French
        ("fr", "Loading.Dashboard") => "Chargement des chantiers... ⏳",
        ("fr", "Loading.WorksiteDetails") => "Chargement des détails du chantier... ⏳",
        ("fr", "Loading.ItemData") => "Chargement des données d'article... ⏳",

        // LOADING MESSAGES - Dutch
        ("nl", "Loading.Dashboard") => "Werkplaatsen laden... ⏳",
        ("nl", "Loading.WorksiteDetails") => "Werkplaatsgegevens laden... ⏳",
        ("nl", "Loading.ItemData") => "Itemgegevens laden... ⏳",

        _ => key // Geef sleutel terug als vertaling niet gevonden
    };

    public string Format(string key, params object[] args)
    {
        var text = GetString(key);
        try
        {
            return string.Format(text, args);
        }
        catch
        {
            return text;
        }
    }
}
