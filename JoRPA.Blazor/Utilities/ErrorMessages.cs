namespace JoRPA.Blazor.Utilities;

/// <summary>
/// Gestructureerde error berichten met context
/// </summary>
public static class ErrorMessages
{
    /// <summary>
    /// PIN validatie errors
    /// </summary>
    public static class Pin
    {
        public static string LengthError() => "PIN moet exact 4 cijfers zijn";

        public static string MaxDigitsError() => "Maximaal 4 cijfers toegestaan";

        public static string MismatchError() =>
            "PIN's komen niet overeen. Zorg ervoor dat je beide PIN's identiek invoert.";

        public static string IncorrectError(int? attemptsRemaining = null) =>
            attemptsRemaining.HasValue
                ? $"Onjuiste PIN. U heeft nog {attemptsRemaining} poging(en) over."
                : "Onjuiste PIN. Probeer opnieuw.";

        public static string LockedOutError(TimeSpan remainingTime) =>
            $"Te veel mislukte pogingen. Probeer over {(int)remainingTime.TotalMinutes} minuten opnieuw.";

        public static string InvalidFormatError() => "PIN mag alleen cijfers (0-9) bevatten";

        public static string NotNumericError() => "Voer alleen getallen in";

        public static string RequiredError() => "PIN is verplicht";

        public static string AlreadySetError() => "PIN is al ingesteld voor deze gebruiker";
    }

    /// <summary>
    /// Gebruiker selectie errors
    /// </summary>
    public static class User
    {
        public static string NotSelectedError() => "Selecteer alstublieft een gebruiker";

        public static string NotFoundError(string userId) => $"Gebruiker met ID '{userId}' niet gevonden";

        public static string NoRolesError() => "Deze gebruiker heeft geen rollen toegewezen";

        public static string LoadError() => "Fout bij het laden van gebruikersinformatie";
    }

    /// <summary>
    /// Werksite errors
    /// </summary>
    public static class Worksite
    {
        public static string NotFoundError(string id) => $"Werkplaats met ID '{id}' niet gevonden";

        public static string LoadError() => "Fout bij het laden van werkplaatsen";

        public static string SaveError() => "Fout bij het opslaan van werkplaatsgegevens";

        public static string InvalidStatusError(string status) => $"Ongeldige status: '{status}'";
    }

    /// <summary>
    /// API/Network errors
    /// </summary>
    public static class Network
    {
        public static string TimeoutError() =>
            "Verzoek heeft te lang geduurd. Controleer uw internetverbinding.";

        public static string ConnectionError() =>
            "Kan geen verbinding maken met de server. Controleer uw internetverbinding.";

        public static string ServerError(int statusCode) =>
            $"Serverfout ({statusCode}). Probeer later opnieuw.";

        public static string UnauthorizedError() =>
            "U bent niet geautoriseerd voor deze actie. Meld u alstublieft af en in.";

        public static string ForbiddenError() => "U bent niet gemachtigd voor deze actie";

        public static string NotFoundError() => "Het aangevraagde resource is niet gevonden";

        public static string ValidationError(string field) => $"Ongeldig veld: {field}";

        public static string GenericError() =>
            "Er is een fout opgetreden. Probeer het later opnieuw.";
    }

    /// <summary>
    /// File/Upload errors
    /// </summary>
    public static class File
    {
        public static string FileTooLargeError(int maxSizeMb) =>
            $"Bestand is te groot. Maximum: {maxSizeMb} MB";

        public static string InvalidFileTypeError(string allowedTypes) =>
            $"Ongeldig bestandstype. Toegestaan: {allowedTypes}";

        public static string UploadError() => "Fout bij uploaden van bestand";

        public static string DeleteError() => "Fout bij verwijderen van bestand";

        public static string NoFileSelectedError() => "Selecteer alstublieft een bestand";
    }

    /// <summary>
    /// Generic errors
    /// </summary>
    public static class Generic
    {
        public static string RequiredError(string fieldName) => $"{fieldName} is verplicht";

        public static string InvalidError(string fieldName) => $"{fieldName} is ongeldig";

        public static string TooLongError(string fieldName, int maxLength) =>
            $"{fieldName} mag niet langer dan {maxLength} karakters zijn";

        public static string TooShortError(string fieldName, int minLength) =>
            $"{fieldName} moet minimaal {minLength} karakters zijn";

        public static string AlreadyExistsError(string fieldName, string value) =>
            $"{fieldName} '{value}' bestaat al";

        public static string NotFoundError(string itemType, string identifier) =>
            $"{itemType} '{identifier}' niet gevonden";

        public static string AccessDeniedError() =>
            "U heeft geen toegang tot deze resource";

        public static string OperationFailedError() =>
            "De bewerking is mislukt. Probeer het later opnieuw";

        public static string UnexpectedError() =>
            "Er is een onverwachte fout opgetreden. Probeer het later opnieuw";
    }

    /// <summary>
    /// Success messages
    /// </summary>
    public static class Success
    {
        public static string PinSetup() => "PIN succesvol ingesteld!";

        public static string LoginSuccess(string userName) => $"Welkom {userName}!";

        public static string Saved() => "Gegevens succesvol opgeslagen";

        public static string Deleted() => "Verwijderd";

        public static string Updated() => "Bijgewerkt";

        public static string Created() => "Aangemaakt";

        public static string Uploaded() => "Geüpload";

        public static string Completed() => "Voltooid";
    }

    /// <summary>
    /// Warning messages
    /// </summary>
    public static class Warning
    {
        public static string UnsavedChanges() =>
            "U heeft niet-opgeslagen wijzigingen. Bent u zeker dat u wilt afsluiten?";

        public static string DeleteConfirmation(string itemName) =>
            $"Weet u zeker dat u '{itemName}' wilt verwijderen? Dit kan niet ongedaan gemaakt worden.";

        public static string SessionExpiring(int minutesRemaining) =>
            $"Uw sessie verloopt over {minutesRemaining} minuten.";

        public static string DataMayBeOutOfDate() =>
            "De gegevens kunnen verouderd zijn. Vernieuw de pagina.";

        public static string OfflineMode() =>
            "U bent offline. Sommige functies zijn niet beschikbaar.";
    }
}

