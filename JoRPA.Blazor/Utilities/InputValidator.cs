using System.Text.RegularExpressions;

namespace JoRPA.Blazor.Utilities;

/// <summary>
/// Input validatie en sanitatie utilities
/// </summary>
public static class InputValidator
{
    /// <summary>
    /// Valideer of PIN correct formaat is
    /// </summary>
    public static bool IsValidPin(string? pin)
    {
        if (string.IsNullOrEmpty(pin))
            return false;

        // PIN moet exact 4 cijfers zijn
        return pin.Length == Constants.PinConstants.PIN_LENGTH && pin.All(char.IsDigit);
    }

    /// <summary>
    /// Valideer of twee PINs gelijk zijn
    /// </summary>
    public static bool PinsMatch(string pin1, string pin2)
    {
        if (string.IsNullOrEmpty(pin1) || string.IsNullOrEmpty(pin2))
            return false;

        return pin1 == pin2;
    }

    /// <summary>
    /// Sanitize user input (remove dangerous characters)
    /// </summary>
    public static string SanitizeInput(string? input)
    {
        if (string.IsNullOrEmpty(input))
            return string.Empty;

        // Remove potentially dangerous characters
        var pattern = @"[<>""\';%()&+]";
        return Regex.Replace(input, pattern, string.Empty);
    }

    /// <summary>
    /// Valideer email adres format
    /// </summary>
    public static bool IsValidEmail(string? email)
    {
        if (string.IsNullOrEmpty(email))
            return false;

        try
        {
            var addr = new System.Net.Mail.MailAddress(email);
            return addr.Address == email;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// Valideer telefoon nummer format
    /// </summary>
    public static bool IsValidPhoneNumber(string? phone)
    {
        if (string.IsNullOrEmpty(phone))
            return false;

        // Belgium phone format: +32 or 0, followed by 8-9 digits
        return Regex.IsMatch(phone, @"^(\+32|0)[0-9]{8,9}$");
    }

    /// <summary>
    /// Valideer postale code format
    /// </summary>
    public static bool IsValidPostalCode(string? postalCode)
    {
        if (string.IsNullOrEmpty(postalCode))
            return false;

        // Belgium postal codes are 4 digits
        return Regex.IsMatch(postalCode, @"^[0-9]{4}$");
    }

    /// <summary>
    /// Valideer lengte van string
    /// </summary>
    public static bool IsWithinLength(string? value, int maxLength)
    {
        if (string.IsNullOrEmpty(value))
            return true;

        return value.Length <= maxLength;
    }

    /// <summary>
    /// Valideer of waarde tussen min en max ligt
    /// </summary>
    public static bool IsWithinRange(decimal value, decimal min, decimal max)
    {
        return value >= min && value <= max;
    }

    /// <summary>
    /// Valideer of URL geldig format is
    /// </summary>
    public static bool IsValidUrl(string? url)
    {
        if (string.IsNullOrEmpty(url))
            return false;

        return Uri.TryCreate(url, UriKind.Absolute, out _);
    }
}


