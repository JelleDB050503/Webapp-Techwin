using Moq;
using Xunit;
using JoRPA.Blazor.Services;
using JoRPA.Blazor.Services.Interfaces;
using JoRPA.Blazor.Models;

namespace JoRPA.Blazor.Tests.Services;

public class ConfigurationServiceTests
{
    private readonly Mock<IUserService> _mockUserService;
    private readonly Mock<IArticleService> _mockArticleService;

    public ConfigurationServiceTests()
    {
        _mockUserService = new Mock<IUserService>();
        _mockArticleService = new Mock<IArticleService>();
    }

    [Fact]
    public async Task GetUsersAsync_WithNoDependencies_ReturnsFallbackUsers()
    {
        var service = new ConfigurationService();

        var result = await service.GetUsersAsync();

        Assert.NotNull(result);
        Assert.NotEmpty(result);
        Assert.Contains(result, u => u.Name == "Admin");
    }

    [Fact]
    public async Task GetUsersAsync_WithUserServiceException_ReturnsFallbackUsers()
    {
        _mockUserService
            .Setup(s => s.GetAllAsync())
            .ThrowsAsync(new Exception("Service error"));

        var service = new ConfigurationService(_mockUserService.Object);

        var result = await service.GetUsersAsync();

        Assert.NotNull(result);
        Assert.NotEmpty(result);
        Assert.Contains(result, u => u.Name == "Admin");
    }

    [Fact]
    public async Task GetUsersAsync_WithBackendUsers_ReturnsBackendUsers()
    {
        var backendUsers = new List<User>
        {
            new() { Id = "1", Name = "BackendUser", Initials = "BU", HasSetupPin = true, Roles = new List<string> { "Installer" } }
        };

        _mockUserService
            .Setup(s => s.GetAllAsync())
            .ReturnsAsync(backendUsers);

        var service = new ConfigurationService(_mockUserService.Object);

        var result = await service.GetUsersAsync();

        Assert.NotNull(result);
        Assert.Contains(result, u => u.Name == "BackendUser");
    }

    [Fact]
    public async Task GetArticlesAsync_WithNoDependencies_ReturnsFallbackArticles()
    {
        var service = new ConfigurationService();

        var result = await service.GetArticlesAsync();

        Assert.NotNull(result);
        Assert.NotEmpty(result);
        Assert.True(result.Count >= 4);
    }

    [Fact]
    public async Task GetArticlesAsync_WithArticleServiceException_ReturnsFallbackArticles()
    {
        _mockArticleService
            .Setup(s => s.GetAllAsync())
            .ThrowsAsync(new Exception("Service error"));

        var service = new ConfigurationService(null, _mockArticleService.Object);

        var result = await service.GetArticlesAsync();

        Assert.NotNull(result);
        Assert.NotEmpty(result);
    }

    [Fact]
    public async Task GetArticlesAsync_FallbackArticlesHaveValidPrices()
    {
        var service = new ConfigurationService();

        var result = await service.GetArticlesAsync();

        Assert.All(result, article =>
        {
            Assert.True(article.Price > 0);
            Assert.NotEmpty(article.Code);
            Assert.NotEmpty(article.Name);
        });
    }
}