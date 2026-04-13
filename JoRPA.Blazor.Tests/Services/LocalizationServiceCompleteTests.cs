using JoRPA.Blazor.Services;

namespace JoRPA.Blazor.Tests.Services;

/// <summary>
/// Unit tests for LocalizationService - Multilingual string resource management
/// Tests language switching, string retrieval, and formatting
/// Supports English (en), French (fr), and Dutch (nl)
/// </summary>
public class LocalizationServiceCompleteTests
{
    private readonly LocalizationService _service;

    public LocalizationServiceCompleteTests()
    {
        _service = new LocalizationService();
    }

    #region CurrentLanguage Tests

    [Fact]
    public void CurrentLanguage_DefaultsToEnglish()
    {
        // Assert
        Assert.Equal("en", _service.CurrentLanguage);
    }

    [Fact]
    public void CurrentLanguage_CanBeSwitchedToFrench()
    {
        // Act
        _service.CurrentLanguage = "fr";

        // Assert
        Assert.Equal("fr", _service.CurrentLanguage);
    }

    [Fact]
    public void CurrentLanguage_CanBeSwitchedToDutch()
    {
        // Act
        _service.CurrentLanguage = "nl";

        // Assert
        Assert.Equal("nl", _service.CurrentLanguage);
    }

    [Fact]
    public void CurrentLanguage_RaisesEventWhenChanged()
    {
        // Arrange
        var eventRaised = false;
        _service.OnLanguageChanged += () => eventRaised = true;

        // Act
        _service.CurrentLanguage = "fr";

        // Assert
        Assert.True(eventRaised);
    }

    [Fact]
    public void CurrentLanguage_DoesNotRaiseEventWhenSetToSameLanguage()
    {
        // Arrange
        var eventCount = 0;
        _service.OnLanguageChanged += () => eventCount++;

        // Act
        _service.CurrentLanguage = "en"; // Already "en"
        _service.CurrentLanguage = "en"; // Set again

        // Assert
        Assert.Equal(0, eventCount);
    }

    [Fact]
    public void CurrentLanguage_RaisesEventMultipleTimes()
    {
        // Arrange
        var eventCount = 0;
        _service.OnLanguageChanged += () => eventCount++;

        // Act
        _service.CurrentLanguage = "fr";
        _service.CurrentLanguage = "nl";
        _service.CurrentLanguage = "en";

        // Assert
        Assert.Equal(3, eventCount);
    }

    #endregion

    #region GetString (Current Language) Tests

    [Fact]
    public void GetString_WithEnglishAndValidKey_ReturnsEnglishString()
    {
        // Arrange
        _service.CurrentLanguage = "en";

        // Act
        var result = _service.GetString("Login.Title");

        // Assert
        Assert.Equal("JoRPA site registration", result);
    }

    [Fact]
    public void GetString_WithFrenchAndValidKey_ReturnsFrenchString()
    {
        // Arrange
        _service.CurrentLanguage = "fr";

        // Act
        var result = _service.GetString("Login.Title");

        // Assert
        Assert.Equal("JoRPA inscription sur le site", result);
    }

    [Fact]
    public void GetString_WithDutchAndValidKey_ReturnsDutchString()
    {
        // Arrange
        _service.CurrentLanguage = "nl";

        // Act
        var result = _service.GetString("Login.Title");

        // Assert
        Assert.Equal("JoRPA werfregistratie", result);
    }

    [Fact]
    public void GetString_WithInvalidKey_ReturnsKeyAsDefault()
    {
        // Act
        var result = _service.GetString("Invalid.Key.That.Does.Not.Exist");

        // Assert
        Assert.Equal("Invalid.Key.That.Does.Not.Exist", result);
    }

    [Fact]
    public void GetString_WithEmptyKey_ReturnsEmptyKey()
    {
        // Act
        var result = _service.GetString("");

        // Assert
        Assert.Equal("", result);
    }

    #endregion

    #region GetString (Specific Language) Tests

    [Fact]
    public void GetString_WithSpecificLanguage_ReturnsCorrectTranslation()
    {
        // Act
        var english = _service.GetString("Dashboard.Title", "en");
        var french = _service.GetString("Dashboard.Title", "fr");
        var dutch = _service.GetString("Dashboard.Title", "nl");

        // Assert
        Assert.Equal("My Worksites", english);
        Assert.Equal("Mes Chantiers", french);
        Assert.Equal("Mijn Werkplaatsen", dutch);
    }

    [Fact]
    public void GetString_WithSpecificLanguage_IgnoresCurrentLanguage()
    {
        // Arrange
        _service.CurrentLanguage = "en";

        // Act
        var result = _service.GetString("Login.Title", "fr");

        // Assert
        Assert.Equal("JoRPA inscription sur le site", result);
    }

    [Fact]
    public void GetString_WithInvalidLanguageCode_ReturnsKeyAsDefault()
    {
        // Act
        var result = _service.GetString("Login.Title", "xx");

        // Assert
        Assert.Equal("Login.Title", result);
    }

    #endregion

    #region Login Page Translations Tests

    [Fact]
    public void GetString_WithLoginKeys_ReturnsAllLanguages()
    {
        // Arrange
        var loginKeys = new[] { "Login.Title", "Login.EnterPin", "Login.SignIn" };

        // Act & Assert
        foreach (var key in loginKeys)
        {
            var english = _service.GetString(key, "en");
            var french = _service.GetString(key, "fr");
            var dutch = _service.GetString(key, "nl");

            Assert.NotNull(english);
            Assert.NotNull(french);
            Assert.NotNull(dutch);
            Assert.NotEqual(english, key);
            Assert.NotEqual(french, key);
            Assert.NotEqual(dutch, key);
        }
    }

    #endregion

    #region Format Tests

    [Fact]
    public void Format_WithValidKeyAndArgs_ReturnsFormattedString()
    {
        // Arrange
        _service.CurrentLanguage = "en";

        // Act
        var result = _service.Format("Notify.Welcome", "John");

        // Assert
        Assert.Equal("Welcome, John!", result);
    }

    [Fact]
    public void Format_WithMultipleArgs_FormatsCorrectly()
    {
        // Arrange
        _service.CurrentLanguage = "en";

        // Act
        var result = _service.Format("Notify.PhotoCaptured", 3);

        // Assert
        Assert.Contains("3", result);
    }

    [Fact]
    public void Format_WithInvalidKey_ReturnsKeyAsIs()
    {
        // Act
        var result = _service.Format("Invalid.Format.Key", "param");

        // Assert
        Assert.Equal("Invalid.Format.Key", result);
    }

    [Fact]
    public void Format_WithWrongNumberOfArgs_ReturnsStringWithoutSubstitution()
    {
        // Arrange
        _service.CurrentLanguage = "en";

        // Act
        var result = _service.Format("Notify.Welcome"); // Missing argument

        // Assert
        // Should not throw, returns original string
        Assert.NotNull(result);
    }

    #endregion

    #region Error Messages Tests

    [Fact]
    public void GetString_WithErrorKeys_ReturnsErrorMessages()
    {
        // Arrange
        var errorKeys = new[] { "Error.Generic", "Error.Timeout", "Error.Offline" };

        // Act & Assert
        foreach (var key in errorKeys)
        {
            var english = _service.GetString(key, "en");
            var french = _service.GetString(key, "fr");
            var dutch = _service.GetString(key, "nl");

            Assert.NotEqual(key, english);
            Assert.NotEqual(key, french);
            Assert.NotEqual(key, dutch);
        }
    }

    #endregion

    #region Common Labels Tests

    [Fact]
    public void GetString_WithCommonLabels_ReturnsCorrectly()
    {
        // Arrange
        var label = "Common.Cancel";

        // Act
        var english = _service.GetString(label, "en");
        var french = _service.GetString(label, "fr");
        var dutch = _service.GetString(label, "nl");

        // Assert
        Assert.Equal("Cancel", english);
        Assert.Equal("Annuler", french);
        Assert.Equal("Annuleren", dutch);
    }

    #endregion

    #region Worksite Detail Tests

    [Fact]
    public void GetString_WithWorksiteDetailKeys_ReturnsCorrectly()
    {
        // Arrange
        var key = "Worksite.Materials";

        // Act
        var english = _service.GetString(key, "en");
        var french = _service.GetString(key, "fr");
        var dutch = _service.GetString(key, "nl");

        // Assert
        Assert.Equal("Materials", english);
        Assert.Equal("Matériaux", french);
        Assert.Equal("Materialen", dutch);
    }

    #endregion

    #region Role Selection Tests

    [Fact]
    public void GetString_WithRoleKeys_ReturnsCorrectly()
    {
        // Arrange
        var roleKey = "Role.Installer";

        // Act
        var english = _service.GetString(roleKey, "en");
        var french = _service.GetString(roleKey, "fr");
        var dutch = _service.GetString(roleKey, "nl");

        // Assert
        Assert.Equal("Installer", english);
        Assert.Equal("Installateur", french);
        Assert.Equal("Installeerder", dutch);
    }

    #endregion

    #region Signature Page Tests

    [Fact]
    public void GetString_WithSignaturePageKeys_ReturnsCorrectly()
    {
        // Arrange
        var key = "Signature.Title";

        // Act
        var english = _service.GetString(key, "en");
        var french = _service.GetString(key, "fr");
        var dutch = _service.GetString(key, "nl");

        // Assert
        Assert.Equal("Work Completion & Sign-off", english);
        Assert.Equal("Achèvement et Fermeture du Travail", french);
        Assert.Equal("Werkafronding & Ondertekening", dutch);
    }

    #endregion

    #region Camera Component Tests

    [Fact]
    public void GetString_WithCameraKeys_ReturnsCorrectly()
    {
        // Arrange
        var key = "Camera.TakePhoto";

        // Act
        var english = _service.GetString(key, "en");
        var french = _service.GetString(key, "fr");
        var dutch = _service.GetString(key, "nl");

        // Assert
        Assert.Equal("Take Photo", english);
        Assert.Equal("Prendre une Photo", french);
        Assert.Equal("Foto Maken", dutch);
    }

    #endregion

    #region Offline Page Tests

    [Fact]
    public void GetString_WithOfflineKeys_ReturnsCorrectly()
    {
        // Arrange
        var key = "Offline.Description";

        // Act
        var english = _service.GetString(key, "en");
        var french = _service.GetString(key, "fr");
        var dutch = _service.GetString(key, "nl");

        // Assert
        Assert.NotNull(english);
        Assert.NotNull(french);
        Assert.NotNull(dutch);
        Assert.Contains("offline", english.ToLower());
    }

    #endregion

    #region Notification Messages Tests

    [Fact]
    public void GetString_WithNotificationKeys_ReturnsCorrectly()
    {
        // Arrange
        var key = "Notify.IncorrectPin";

        // Act
        var english = _service.GetString(key, "en");
        var french = _service.GetString(key, "fr");
        var dutch = _service.GetString(key, "nl");

        // Assert
        Assert.NotEqual(key, english);
        Assert.NotEqual(key, french);
        Assert.NotEqual(key, dutch);
        Assert.Contains("PIN", english);
        Assert.Contains("PIN", french);
        Assert.Contains("PIN", dutch);
    }

    #endregion

    #region Multiple Language Switches Tests

    [Fact]
    public void LanguageSwitching_WorksMultipleTimes()
    {
        // Arrange
        _service.CurrentLanguage = "en";
        var english = _service.GetString("Dashboard.Title");

        // Act - Switch to French
        _service.CurrentLanguage = "fr";
        var french = _service.GetString("Dashboard.Title");

        // Act - Switch to Dutch
        _service.CurrentLanguage = "nl";
        var dutch = _service.GetString("Dashboard.Title");

        // Act - Switch back to English
        _service.CurrentLanguage = "en";
        var englishAgain = _service.GetString("Dashboard.Title");

        // Assert
        Assert.Equal(english, englishAgain);
        Assert.NotEqual(english, french);
        Assert.NotEqual(french, dutch);
    }

    #endregion

    #region Edge Cases Tests

    [Fact]
    public void GetString_WithNullKey_ReturnsNull()
    {
        // Act
        var result = _service.GetString(null!);

        // Assert - null key returns null (default case in switch)
        Assert.Null(result);
    }

    [Fact]
    public void GetString_WithWhitespaceKey_ReturnsAsIs()
    {
        // Act
        var result = _service.GetString("   ");

        // Assert
        Assert.Equal("   ", result);
    }

    [Fact]
    public void CurrentLanguage_PreservesValueAfterGetString()
    {
        // Arrange
        _service.CurrentLanguage = "fr";

        // Act
        var result = _service.GetString("Login.Title");

        // Assert
        Assert.Equal("fr", _service.CurrentLanguage);
    }

    #endregion

    #region Consistency Tests

    [Fact]
    public void MultipleCallsSameKey_ReturnSameValue()
    {
        // Act
        var result1 = _service.GetString("Login.Title");
        var result2 = _service.GetString("Login.Title");
        var result3 = _service.GetString("Login.Title");

        // Assert
        Assert.Equal(result1, result2);
        Assert.Equal(result2, result3);
    }

    #endregion
}


