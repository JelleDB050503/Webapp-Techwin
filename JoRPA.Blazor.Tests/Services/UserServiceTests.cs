

using JoRPA.Blazor.Models;
using JoRPA.Blazor.Services;
using JoRPA.Blazor.Services.Interfaces;
using Moq;
using System.Net;
using System.Text.Json;

namespace JoRPA.Blazor.Tests.Services;

/// <summary>
/// Unittests voor UserService - Gebruikersbeheer via OData API
/// Test ophalen en filteren van gebruikersgegevens
/// </summary>
public class UserServiceTests
{
    private readonly Mock<IODataService> _mockODataService;
    private readonly Mock<IErrorService> _mockErrorService;
    private readonly UserService _service;

    public UserServiceTests()
    {
        _mockODataService = new Mock<IODataService>(MockBehavior.Loose);
        _mockErrorService = new Mock<IErrorService>(MockBehavior.Loose);
        _service = new UserService(_mockODataService.Object, _mockErrorService.Object);
    }

    #region GetAllAsync Tests

    [Fact]
    public async Task GetAllAsync_WithValidResponse_ReturnsAllUsers()
    {
        // Arrange
        var users = new List<User>
        {
            new() { Id = "user1", Name = "John Doe", Initials = "JD", Roles = new List<string> { "Installer" } },
            new() { Id = "user2", Name = "Jane Smith", Initials = "JS", Roles = new List<string> { "TeamLeader" } },
            new() { Id = "user3", Name = "Bob Johnson", Initials = "BJ", Roles = new List<string> { "Backoffice" } }
        };

        var response = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(
                JsonSerializer.Serialize(new Models.ODataResponse<User> { Value = users }),
                System.Text.Encoding.UTF8,
                "application/json")
        };

        _mockODataService.Setup(o => o.GetAsync("Users", null))
            .ReturnsAsync(response);

        // Act
        var result = await _service.GetAllAsync();

        // Assert
        Assert.NotNull(result);
        Assert.Equal(3, result.Count);
        Assert.Equal("user1", result[0].Id);
        Assert.Equal("John Doe", result[0].Name);
    }

    [Fact]
    public async Task GetAllAsync_WithEmptyResponse_ReturnsEmptyList()
    {
        // Arrange
        var response = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(
                JsonSerializer.Serialize(new Models.ODataResponse<User> { Value = new List<User>() }),
                System.Text.Encoding.UTF8,
                "application/json")
        };

        _mockODataService.Setup(o => o.GetAsync("Users", null))
            .ReturnsAsync(response);

        // Act
        var result = await _service.GetAllAsync();

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result);
    }

    [Fact]
    public async Task GetAllAsync_WithServerError_ReturnsNullAndHandlesError()
    {
        // Arrange
        var response = new HttpResponseMessage(HttpStatusCode.InternalServerError);

        _mockODataService.Setup(o => o.GetAsync("Users", null))
            .ReturnsAsync(response);

        _mockErrorService.Setup(e => e.CreateHttpError(response, "User ophalen mislukt"))
            .Returns(new AppError { Title = "Error", Message = "Server error" });

        // Act
        var result = await _service.GetAllAsync();

        // Assert
        Assert.Null(result);
        _mockErrorService.Verify(e => e.HandleError(It.IsAny<AppError>()), Times.Once);
    }

    [Fact]
    public async Task GetAllAsync_WithException_ReturnsNullAndHandlesError()
    {
        // Arrange
        _mockODataService.Setup(o => o.GetAsync("Users", null))
            .ThrowsAsync(new HttpRequestException("Network error"));

        _mockErrorService.Setup(e => e.CreateExceptionError(It.IsAny<Exception>(), "Fout bij ophalen Users"))
            .Returns(new AppError { Title = "Error", Message = "Network error" });

        // Act
        var result = await _service.GetAllAsync();

        // Assert
        Assert.Null(result);
        _mockErrorService.Verify(e => e.HandleError(It.IsAny<AppError>()), Times.Once);
    }

    #endregion

    #region GetByIdAsync (int) Tests

    [Fact]
    public async Task GetByIdAsync_IntOverload_WithValidId_ReturnsUser()
    {
        // Arrange
        var user = new User { Id = "user1", Name = "John Doe", Initials = "JD", Roles = new List<string> { "Installer" } };
        var response = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(
                JsonSerializer.Serialize(user),
                System.Text.Encoding.UTF8,
                "application/json")
        };

        _mockODataService.Setup(o => o.GetByIdAsync("Users", 1, null))
            .ReturnsAsync(response);

        // Act
        var result = await _service.GetByIdAsync(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("John Doe", result.Name);
    }

    [Fact]
    public async Task GetByIdAsync_IntOverload_WithInvalidId_ReturnsNull()
    {
        // Arrange
        var response = new HttpResponseMessage(HttpStatusCode.NotFound);

        _mockODataService.Setup(o => o.GetByIdAsync("Users", 999, null))
            .ReturnsAsync(response);

        _mockErrorService.Setup(e => e.CreateHttpError(response, "User 999 niet gevonden"))
            .Returns(new AppError { Title = "Error", Message = "Not found" });

        // Act
        var result = await _service.GetByIdAsync(999);

        // Assert
        Assert.Null(result);
    }

    #endregion

    #region GetByIdAsync (string) Tests

    [Fact]
    public async Task GetByIdAsync_StringOverload_WithValidId_ReturnsUser()
    {
        // Arrange
        var userId = "user-123";
        var user = new User { Id = userId, Name = "John Doe", Initials = "JD", Roles = new List<string> { "Installer" } };
        var users = new List<User> { user };

        var response = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(
                JsonSerializer.Serialize(new Models.ODataResponse<User> { Value = users }),
                System.Text.Encoding.UTF8,
                "application/json")
        };

        _mockODataService.Setup(o => o.GetAsync("Users", It.IsAny<ODataQueryOptions>()))
            .ReturnsAsync(response);

        // Act
        var result = await _service.GetByIdAsync(userId);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(userId, result.Id);
        Assert.Equal("John Doe", result.Name);
    }

    [Fact]
    public async Task GetByIdAsync_StringOverload_WithInvalidId_ReturnsNull()
    {
        // Arrange
        var userId = "invalid-user";
        var response = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(
                JsonSerializer.Serialize(new Models.ODataResponse<User> { Value = new List<User>() }),
                System.Text.Encoding.UTF8,
                "application/json")
        };

        _mockODataService.Setup(o => o.GetAsync("Users", It.IsAny<ODataQueryOptions>()))
            .ReturnsAsync(response);

        // Act
        var result = await _service.GetByIdAsync(userId);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task GetByIdAsync_StringOverload_BuildsCorrectFilter()
    {
        // Arrange
        var userId = "user-123";
        var response = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(
                JsonSerializer.Serialize(new Models.ODataResponse<User> { Value = new List<User>() }),
                System.Text.Encoding.UTF8,
                "application/json")
        };

        _mockODataService.Setup(o => o.GetAsync("Users", It.IsAny<ODataQueryOptions>()))
            .ReturnsAsync(response);

        // Act
        await _service.GetByIdAsync(userId);

        // Assert
        _mockODataService.Verify(o => o.GetAsync("Users",
            It.Is<ODataQueryOptions>(opts => opts.Filter != null && opts.Filter.Contains($"'{userId}'"))));
    }

    [Fact]
    public async Task GetByIdAsync_StringOverload_WithSpecialCharacters_EscapesForOData()
    {
        // Arrange
        var userId = "user'123";
        var response = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(
                JsonSerializer.Serialize(new Models.ODataResponse<User> { Value = new List<User>() }),
                System.Text.Encoding.UTF8,
                "application/json")
        };

        _mockODataService.Setup(o => o.GetAsync("Users", It.IsAny<ODataQueryOptions>()))
            .ReturnsAsync(response);

        // Act
        await _service.GetByIdAsync(userId);

        // Assert
        // Verify filter contains escaped quotes
        _mockODataService.Verify(o => o.GetAsync("Users",
            It.Is<ODataQueryOptions>(opts => opts.Filter != null && opts.Filter.Contains("''"))));
    }

    [Fact]
    public async Task GetByIdAsync_StringOverload_WithServerError_ReturnsNull()
    {
        // Arrange
        var userId = "user-123";
        var response = new HttpResponseMessage(HttpStatusCode.InternalServerError);

        _mockODataService.Setup(o => o.GetAsync("Users", It.IsAny<ODataQueryOptions>()))
            .ReturnsAsync(response);

        _mockErrorService.Setup(e => e.CreateHttpError(response, $"Gebruiker {userId} niet gevonden"))
            .Returns(new AppError { Title = "Error", Message = "Server error" });

        // Act
        var result = await _service.GetByIdAsync(userId);

        // Assert
        Assert.Null(result);
        _mockErrorService.Verify(e => e.HandleError(It.IsAny<AppError>()), Times.Once);
    }

    [Fact]
    public async Task GetByIdAsync_StringOverload_WithException_ReturnsNullAndHandlesError()
    {
        // Arrange
        var userId = "user-123";
        _mockODataService.Setup(o => o.GetAsync("Users", It.IsAny<ODataQueryOptions>()))
            .ThrowsAsync(new HttpRequestException("Network error"));

        _mockErrorService.Setup(e => e.CreateExceptionError(It.IsAny<Exception>(), $"Fout bij ophalen gebruiker {userId}"))
            .Returns(new AppError { Title = "Error", Message = "Network error" });

        // Act
        var result = await _service.GetByIdAsync(userId);

        // Assert
        Assert.Null(result);
        _mockErrorService.Verify(e => e.HandleError(It.IsAny<AppError>()), Times.Once);
    }

    [Fact]
    public async Task GetByIdAsync_StringOverload_WithMultipleMatches_ReturnsFirst()
    {
        // Arrange
        var userId = "user-123";
        var users = new List<User>
        {
            new() { Id = userId, Name = "First Match", Initials = "FM", Roles = new List<string>() },
            new() { Id = userId, Name = "Second Match", Initials = "SM", Roles = new List<string>() }
        };

        var response = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(
                JsonSerializer.Serialize(new Models.ODataResponse<User> { Value = users }),
                System.Text.Encoding.UTF8,
                "application/json")
        };

        _mockODataService.Setup(o => o.GetAsync("Users", It.IsAny<ODataQueryOptions>()))
            .ReturnsAsync(response);

        // Act
        var result = await _service.GetByIdAsync(userId);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("First Match", result.Name);
    }

    #endregion

    #region User Role Tests

    [Fact]
    public async Task GetAllAsync_WithMultipleRoles_ReturnsUsersWithRoles()
    {
        // Arrange
        var users = new List<User>
        {
            new()
            {
                Id = "user1",
                Name = "John",
                Initials = "J",
                Roles = new List<string> { "Installer", "TeamLeader" }
            }
        };

        var response = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(
                JsonSerializer.Serialize(new Models.ODataResponse<User> { Value = users }),
                System.Text.Encoding.UTF8,
                "application/json")
        };

        _mockODataService.Setup(o => o.GetAsync("Users", null))
            .ReturnsAsync(response);

        // Act
        var result = await _service.GetAllAsync();

        // Assert
        Assert.NotNull(result);
        Assert.Single(result);
        Assert.Equal(2, result[0].Roles.Count);
        Assert.Contains("Installer", result[0].Roles);
        Assert.Contains("TeamLeader", result[0].Roles);
    }

    #endregion

    #region Constructor Tests

    [Fact]
    public void Constructor_WithValidDependencies_Succeeds()
    {
        // Act & Assert
        Assert.NotNull(_service);
    }

    #endregion

    #region Error Types Tests

    [Fact]
    public async Task GetAllAsync_With401Error_CreatesUnauthorizedError()
    {
        // Arrange
        var response = new HttpResponseMessage(HttpStatusCode.Unauthorized);

        _mockODataService.Setup(o => o.GetAsync("Users", null))
            .ReturnsAsync(response);

        _mockErrorService.Setup(e => e.CreateHttpError(response, "User ophalen mislukt"))
            .Returns(new AppError { Title = "Error", Message = "Error", Type = ErrorType.Unauthorized });

        // Act
        await _service.GetAllAsync();

        // Assert
        _mockErrorService.Verify(e => e.CreateHttpError(response, "User ophalen mislukt"), Times.Once);
    }

    [Fact]
    public async Task GetAllAsync_With403Error_CreatesForbiddenError()
    {
        // Arrange
        var response = new HttpResponseMessage(HttpStatusCode.Forbidden);

        _mockODataService.Setup(o => o.GetAsync("Users", null))
            .ReturnsAsync(response);

        _mockErrorService.Setup(e => e.CreateHttpError(response, "User ophalen mislukt"))
            .Returns(new AppError { Title = "Error", Message = "Error", Type = ErrorType.Forbidden });

        // Act
        await _service.GetAllAsync();

        // Assert
        _mockErrorService.Verify(e => e.CreateHttpError(response, "User ophalen mislukt"), Times.Once);
    }

    #endregion
}




