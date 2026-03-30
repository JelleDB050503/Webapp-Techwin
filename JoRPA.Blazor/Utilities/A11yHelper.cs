namespace JoRPA.Blazor.Utilities;

/// <summary>
/// Accessibility utilities voor ARIA labels en semantische HTML
/// </summary>
public static class A11yHelper
{
    /// <summary>
    /// Genereer ARIA label voor gebruiker selectie
    /// </summary>
    public static string GetUserAriaLabel(string userName) =>
        $"Selecteer {userName}";

    /// <summary>
    /// Genereer ARIA label voor PIN invoer
    /// </summary>
    public static string GetPinEnteredAriaLabel(int digitsEntered) =>
        digitsEntered == 1
            ? "1 cijfer ingevoerd van 4"
            : $"{digitsEntered} cijfers ingevoerd van 4";

    /// <summary>
    /// Genereer ARIA label voor PIN dot
    /// </summary>
    public static string GetPinDotAriaLabel(int position, bool filled) =>
        filled
            ? $"Positie {position}: ingevuld"
            : $"Positie {position}: leeg";

    /// <summary>
    /// Genereer ARIA label voor rol selectie
    /// </summary>
    public static string GetRoleAriaLabel(string roleName) =>
        $"Selecteer {roleName} rol";

    /// <summary>
    /// Genereer ARIA label voor werksite
    /// </summary>
    public static string GetWorksiteAriaLabel(string address, string city) =>
        $"Werkplaats: {address}, {city}";

    /// <summary>
    /// Genereer ARIA label voor form button
    /// </summary>
    public static string GetFormButtonAriaLabel(string buttonText, string formName) =>
        $"{buttonText} in {formName} formulier";

    /// <summary>
    /// Genereer ARIA label voor delete action
    /// </summary>
    public static string GetDeleteAriaLabel(string itemName) =>
        $"Verwijder {itemName}";

    /// <summary>
    /// Genereer ARIA label voor edit action
    /// </summary>
    public static string GetEditAriaLabel(string itemName) =>
        $"Bewerk {itemName}";

    /// <summary>
    /// Genereer ARIA label voor loading state
    /// </summary>
    public static string GetLoadingAriaLabel() =>
        "Bezig met laden, alstublieft wachten...";

    /// <summary>
    /// Genereer ARIA label voor error message
    /// </summary>
    public static string GetErrorAriaLabel(string errorMessage) =>
        $"Fout: {errorMessage}";

    /// <summary>
    /// Genereer ARIA label voor success message
    /// </summary>
    public static string GetSuccessAriaLabel(string message) =>
        $"Succes: {message}";

    /// <summary>
    /// Get appropriate ARIA role voor element
    /// </summary>
    public static string GetAriaRole(ElementType elementType) => elementType switch
    {
        ElementType.Alert => "alert",
        ElementType.Status => "status",
        ElementType.Navigation => "navigation",
        ElementType.Main => "main",
        ElementType.Complementary => "complementary",
        ElementType.Region => "region",
        ElementType.Dialog => "dialog",
        ElementType.Form => "form",
        ElementType.Button => "button",
        ElementType.Heading => "heading",
        _ => "generic"
    };

    /// <summary>
    /// Genereer ARIA live region announcement
    /// </summary>
    public static string GetAriaLive(AnnouncementType announcementType) => announcementType switch
    {
        AnnouncementType.Polite => "polite",
        AnnouncementType.Assertive => "assertive",
        _ => "off"
    };

    /// <summary>
    /// Controleer of text color contrast voldoende is (WCAG AA)
    /// </summary>
    public static bool HasSufficientContrast(string foregroundHex, string backgroundHex)
    {
        try
        {
            var fgColor = ParseHexColor(foregroundHex);
            var bgColor = ParseHexColor(backgroundHex);

            var fgLuminance = GetRelativeLuminance(fgColor);
            var bgLuminance = GetRelativeLuminance(bgColor);

            var contrast = (Math.Max(fgLuminance, bgLuminance) + 0.05) /
                          (Math.Min(fgLuminance, bgLuminance) + 0.05);

            // WCAG AA requires 4.5:1 for normal text, 3:1 for large text
            return contrast >= 4.5;
        }
        catch
        {
            return true; // Assume ok if parsing fails
        }
    }

    /// <summary>
    /// Parse hex color string (e.g., "#FF0000") to RGB tuple
    /// </summary>
    private static (double R, double G, double B) ParseHexColor(string hex)
    {
        hex = hex.TrimStart('#');

        if (hex.Length != 6)
            throw new ArgumentException("Invalid hex color format");

        var r = Convert.ToInt32(hex.Substring(0, 2), 16) / 255.0;
        var g = Convert.ToInt32(hex.Substring(2, 2), 16) / 255.0;
        var b = Convert.ToInt32(hex.Substring(4, 2), 16) / 255.0;

        return (r, g, b);
    }

    /// <summary>
    /// Calculate relative luminance per WCAG spec
    /// </summary>
    private static double GetRelativeLuminance((double R, double G, double B) color)
    {
        var r = color.R <= 0.03928 ? color.R / 12.92 : Math.Pow((color.R + 0.055) / 1.055, 2.4);
        var g = color.G <= 0.03928 ? color.G / 12.92 : Math.Pow((color.G + 0.055) / 1.055, 2.4);
        var b = color.B <= 0.03928 ? color.B / 12.92 : Math.Pow((color.B + 0.055) / 1.055, 2.4);

        return 0.2126 * r + 0.7152 * g + 0.0722 * b;
    }
}

/// <summary>
/// Element types voor ARIA roles
/// </summary>
public enum ElementType
{
    Alert,
    Status,
    Navigation,
    Main,
    Complementary,
    Region,
    Dialog,
    Form,
    Button,
    Heading
}

/// <summary>
/// Announcement types voor ARIA live regions
/// </summary>
public enum AnnouncementType
{
    Off,
    Polite,
    Assertive
}

