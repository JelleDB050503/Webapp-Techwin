using Moq;
using Xunit;
using JoRPA.Blazor.Services;
using JoRPA.Blazor.Models;

namespace JoRPA.Blazor.Tests.Services;

/// <summary>
/// Unit tests for ConfigurationService
/// Tests configuration data retrieval with fallback handling
/// </summary>
public class ConfigurationServiceTests
{
    private readonly Mock<UserService> _mockUserService;
    private readonly Mock<ArticleService> _mockArticleService;

    public ConfigurationServiceTests()
    {
        _mockUserService = new Mock<UserService>();
        _mockArticleService = new Mock<ArticleService>();
    }

    #region GetUsersAsync Tests

    [Fact]
    public async Task GetUsersAsync_WithNoDependencies_ReturnsFallbackUsers()
    {
        // Arrange
        var service = new ConfigurationService();

        // Act
        var result = await service.GetUsersAsync();

        // Assert
        Assert.NotNull(result);
        Assert.NotEmpty(result);
        Assert.Contains(result, u => u.Name == "Admin");
    }

    [Fact]
    public async Task GetUsersAsync_WithUserServiceException_ReturnsFallbackUsers()
    {
        // Arrange
        _mockUserService
            .Setup(s => s.GetAllAsync(It.IsAny<ODataQueryOptions?>()))
            .ThrowsAsync(new Exception("Service error"));

        var service = new ConfigurationService(_mockUserService.Object);

        // Act
        var result = await service.GetUsersAsync();

        // Assert
        Assert.NotNull(result);
        Assert.NotEmpty(result);
    }

    [Fact]
    public async Task GetUsersAsync_WithBackendUsers_ReturnsBackendUsers()
    {
        // Arrange
        var backendUsers = new List<User>
        {
            new() { Id = "1", Name = "BackendUser", HasSetupPin = true }
        };

        _mockUserService
            .Setup(s => s.GetAllAsync(It.IsAny<ODataQueryOptions?>()))
            .ReturnsAsync(backendUsers);

        var service = new ConfigurationService(_mockUserService.Object);

        // Act
        var result = await service.GetUsersAsync();

        // Assert
        Assert.NotNull(result);
        Assert.Contains(result, u => u.Name == "BackendUser");
    }

    #endregion

    #region GetArticlesAsync Tests

    [Fact]
    public async Task GetArticlesAsync_WithNoDependencies_ReturnsFallbackArticles()
    {
        // Arrange
        var service = new ConfigurationService();

        // Act
        var result = await service.GetArticlesAsync();

        // Assert
        Assert.NotNull(result);
        Assert.NotEmpty(result);
        Assert.True(result.Count >= 4); // At least 4 fallback articles
    }

    [Fact]
    public async Task GetArticlesAsync_WithArticleServiceException_ReturnsFallbackArticles()
    {
        // Arrange
        _mockArticleService
            .Setup(s => s.GetAllAsync(It.IsAny<ODataQueryOptions?>()))
            .ThrowsAsync(new Exception("Service error"));

        var service = new ConfigurationService(null, _mockArticleService.Object);

        // Act
        var result = await service.GetArticlesAsync();

        // Assert
        Assert.NotNull(result);
        Assert.NotEmpty(result);
    }

    [Fact]
    public async Task GetArticlesAsync_FallbackArticlesHaveValidPrices()
    {
        // Arrange
        var service = new ConfigurationService();

        // Act
        var result = await service.GetArticlesAsync();

        // Assert
        Assert.All(result, article =>
        {
            Assert.True(article.Price > 0);
            Assert.NotEmpty(article.Code);
            Assert.NotEmpty(article.Name);
        });
    }

    #endregion
}

