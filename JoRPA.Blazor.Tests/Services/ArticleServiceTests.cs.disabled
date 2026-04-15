using JoRPA.Blazor.Models;
using JoRPA.Blazor.Services;
using JoRPA.Blazor.Services.Interfaces;
using Moq;
using System.Net;
using System.Text.Json;

namespace JoRPA.Blazor.Tests.Services;

/// <summary>
/// Unittests voor ArticleService - Beheer van artikelen/materialen via OData
/// Test zoeken, filteren en lookupfunctionaliteit
/// </summary>
public class ArticleServiceTests
{
    private readonly Mock<IODataService> _mockODataService;
    private readonly Mock<IErrorService> _mockErrorService;
    private readonly ArticleService _service;

    public ArticleServiceTests()
    {
        _mockODataService = new Mock<IODataService>();
        _mockErrorService = new Mock<IErrorService>();
        _service = new ArticleService(_mockODataService.Object, _mockErrorService.Object);
    }

    #region GetAllAsync Tests

    [Fact]
    public async Task GetAllAsync_WithSuccessResponse_ReturnsArticles()
    {
        // Arrange
        var articles = new List<Article>
        {
            new() { Code = "ART001", Name = "Article 1", Unit = "pcs", Price = 10m },
            new() { Code = "ART002", Name = "Article 2", Unit = "box", Price = 20m }
        };

        var response = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(
                JsonSerializer.Serialize(new Models.ODataResponse<Article> { Value = articles }),
                System.Text.Encoding.UTF8,
                "application/json")
        };

        _mockODataService.Setup(o => o.GetAsync("Articles", null))
            .ReturnsAsync(response);

        // Act
        var result = await _service.GetAllAsync();

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.Count);
        Assert.Equal("ART001", result[0].Code);
    }

    [Fact]
    public async Task GetAllAsync_WithEmptyResponse_ReturnsEmptyList()
    {
        // Arrange
        var response = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(
                JsonSerializer.Serialize(new Models.ODataResponse<Article> { Value = new List<Article>() }),
                System.Text.Encoding.UTF8,
                "application/json")
        };

        _mockODataService.Setup(o => o.GetAsync("Articles", null))
            .ReturnsAsync(response);

        // Act
        var result = await _service.GetAllAsync();

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result);
    }

    [Fact]
    public async Task GetAllAsync_WithFailureResponse_ReturnsNull()
    {
        // Arrange
        var response = new HttpResponseMessage(HttpStatusCode.InternalServerError);

        _mockODataService.Setup(o => o.GetAsync("Articles", null))
            .ReturnsAsync(response);

        _mockErrorService.Setup(e => e.CreateHttpError(response, "Article ophalen mislukt"))
            .Returns(new AppError { Title = "Error", Message = "Error" });

        // Act
        var result = await _service.GetAllAsync();

        // Assert
        Assert.Null(result);
        _mockErrorService.Verify(e => e.HandleError(It.IsAny<AppError>()), Times.Once);
    }

    #endregion

    #region SearchAsync Tests

    [Fact]
    public async Task SearchAsync_WithValidSearchTerm_ReturnsMatchingArticles()
    {
        // Arrange
        var searchTerm = "bolt";
        var articles = new List<Article>
        {
            new() { Code = "BOLT001", Name = "Bolt M10", Unit = "pcs", Price = 5m },
            new() { Code = "BOLT002", Name = "Bolt M12", Unit = "pcs", Price = 6m }
        };

        var response = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(
                JsonSerializer.Serialize(new Models.ODataResponse<Article> { Value = articles }),
                System.Text.Encoding.UTF8,
                "application/json")
        };

        _mockODataService.Setup(o => o.GetAsync("Articles", It.IsAny<ODataQueryOptions>()))
            .ReturnsAsync(response);

        // Act
        var result = await _service.SearchAsync(searchTerm);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.Count);
    }

    [Fact]
    public async Task SearchAsync_WithEmptySearchTerm_ReturnsAllArticles()
    {
        // Arrange
        var articles = new List<Article>
        {
            new() { Code = "ART001", Name = "Article 1", Unit = "pcs", Price = 10m }
        };

        var response = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(
                JsonSerializer.Serialize(new Models.ODataResponse<Article> { Value = articles }),
                System.Text.Encoding.UTF8,
                "application/json")
        };

        _mockODataService.Setup(o => o.GetAsync("Articles", null))
            .ReturnsAsync(response);

        // Act
        var result = await _service.SearchAsync("");

        // Assert
        Assert.NotNull(result);
        _mockODataService.Verify(o => o.GetAsync("Articles", null), Times.Once);
    }

    [Fact]
    public async Task SearchAsync_WithWhitespaceSearchTerm_ReturnsAllArticles()
    {
        // Arrange
        var articles = new List<Article>
        {
            new() { Code = "ART001", Name = "Article 1", Unit = "pcs", Price = 10m }
        };

        var response = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(
                JsonSerializer.Serialize(new Models.ODataResponse<Article> { Value = articles }),
                System.Text.Encoding.UTF8,
                "application/json")
        };

        _mockODataService.Setup(o => o.GetAsync("Articles", null))
            .ReturnsAsync(response);

        // Act
        var result = await _service.SearchAsync("   ");

        // Assert
        Assert.NotNull(result);
    }

    [Fact]
    public async Task SearchAsync_WithSpecialCharacters_EscapesForOData()
    {
        // Arrange
        var searchTerm = "Article's Test";
        var response = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(
                JsonSerializer.Serialize(new Models.ODataResponse<Article> { Value = new List<Article>() }),
                System.Text.Encoding.UTF8,
                "application/json")
        };

        _mockODataService.Setup(o => o.GetAsync("Articles", It.IsAny<ODataQueryOptions>()))
            .ReturnsAsync(response);

        // Act
        var result = await _service.SearchAsync(searchTerm);

        // Assert
        Assert.NotNull(result);
        // Verify that OData service was called with escaped quotes
        _mockODataService.Verify(o => o.GetAsync("Articles",
            It.Is<ODataQueryOptions>(opts => opts.Filter != null &&  opts.Filter.Contains("''"))));
    }

    [Fact]
    public async Task SearchAsync_WithFailureResponse_ReturnsNull()
    {
        // Arrange
        var response = new HttpResponseMessage(HttpStatusCode.BadRequest);

        _mockODataService.Setup(o => o.GetAsync("Articles", It.IsAny<ODataQueryOptions>()))
            .ReturnsAsync(response);

        _mockErrorService.Setup(e => e.CreateHttpError(response, "Artikel zoeken mislukt"))
            .Returns(new AppError { Title = "Error", Message = "Error" });

        // Act
        var result = await _service.SearchAsync("test");

        // Assert
        Assert.Null(result);
        _mockErrorService.Verify(e => e.HandleError(It.IsAny<AppError>()), Times.Once);
    }

    [Fact]
    public async Task SearchAsync_WithException_ReturnsNullAndHandlesError()
    {
        // Arrange
        _mockODataService.Setup(o => o.GetAsync("Articles", It.IsAny<ODataQueryOptions>()))
            .ThrowsAsync(new Exception("Network error"));

        _mockErrorService.Setup(e => e.CreateExceptionError(It.IsAny<Exception>(), "Fout bij zoeken artikelen"))
            .Returns(new AppError { Title = "Error", Message = "Error" });

        // Act
        var result = await _service.SearchAsync("test");

        // Assert
        Assert.Null(result);
        _mockErrorService.Verify(e => e.HandleError(It.IsAny<AppError>()), Times.Once);
    }

    #endregion

    #region GetByCodeAsync Tests

    [Fact]
    public async Task GetByCodeAsync_WithValidCode_ReturnsArticle()
    {
        // Arrange
        var code = "ART001";
        var article = new Article { Code = code, Name = "Test Article", Unit = "pcs", Price = 10m };
        var articles = new List<Article> { article };

        var response = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(
                JsonSerializer.Serialize(new Models.ODataResponse<Article> { Value = articles }),
                System.Text.Encoding.UTF8,
                "application/json")
        };

        _mockODataService.Setup(o => o.GetAsync("Articles", It.IsAny<ODataQueryOptions>()))
            .ReturnsAsync(response);

        // Act
        var result = await _service.GetByCodeAsync(code);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(code, result.Code);
    }

    [Fact]
    public async Task GetByCodeAsync_WithNonExistentCode_ReturnsNull()
    {
        // Arrange
        var response = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(
                JsonSerializer.Serialize(new Models.ODataResponse<Article> { Value = new List<Article>() }),
                System.Text.Encoding.UTF8,
                "application/json")
        };

        _mockODataService.Setup(o => o.GetAsync("Articles", It.IsAny<ODataQueryOptions>()))
            .ReturnsAsync(response);

        // Act
        var result = await _service.GetByCodeAsync("NONEXISTENT");

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task GetByCodeAsync_WithSpecialCharactersInCode_EscapesForOData()
    {
        // Arrange
        var code = "ART'001";
        var response = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(
                JsonSerializer.Serialize(new Models.ODataResponse<Article> { Value = new List<Article>() }),
                System.Text.Encoding.UTF8,
                "application/json")
        };

        _mockODataService.Setup(o => o.GetAsync("Articles", It.IsAny<ODataQueryOptions>()))
            .ReturnsAsync(response);

        // Act
        await _service.GetByCodeAsync(code);

        // Assert
        _mockODataService.Verify(o => o.GetAsync("Articles",
            It.Is<ODataQueryOptions>(opts => opts.Filter != null && opts.Filter.Contains("''"))), Times.Once);
    }

    [Fact]
    public async Task GetByCodeAsync_WithFailureResponse_ReturnsNull()
    {
        // Arrange
        var response = new HttpResponseMessage(HttpStatusCode.NotFound);

        _mockODataService.Setup(o => o.GetAsync("Articles", It.IsAny<ODataQueryOptions>()))
            .ReturnsAsync(response);

        _mockErrorService.Setup(e => e.CreateHttpError(It.IsAny<HttpResponseMessage>(), It.IsAny<string>()))
            .Returns(new AppError { Title = "Error", Message = "Not found" });

        // Act
        var result = await _service.GetByCodeAsync("ART001");

        // Assert
        Assert.Null(result);
        _mockErrorService.Verify(e => e.HandleError(It.IsAny<AppError>()), Times.Once);
    }

    #endregion

    #region GetByUnitAsync Tests

    [Fact]
    public async Task GetByUnitAsync_WithValidUnit_ReturnsArticles()
    {
        // Arrange
        var unit = "pcs";
        var articles = new List<Article>
        {
            new() { Code = "ART001", Name = "Article 1", Unit = unit, Price = 10m },
            new() { Code = "ART002", Name = "Article 2", Unit = unit, Price = 15m }
        };

        var response = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(
                JsonSerializer.Serialize(new Models.ODataResponse<Article> { Value = articles }),
                System.Text.Encoding.UTF8,
                "application/json")
        };

        _mockODataService.Setup(o => o.GetAsync("Articles", It.IsAny<ODataQueryOptions>()))
            .ReturnsAsync(response);

        // Act
        var result = await _service.GetByUnitAsync(unit);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.Count);
        Assert.All(result, a => Assert.Equal(unit, a.Unit));
    }

    [Fact]
    public async Task GetByUnitAsync_WithNonExistentUnit_ReturnsEmpty()
    {
        // Arrange
        var response = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(
                JsonSerializer.Serialize(new Models.ODataResponse<Article> { Value = new List<Article>() }),
                System.Text.Encoding.UTF8,
                "application/json")
        };

        _mockODataService.Setup(o => o.GetAsync("Articles", It.IsAny<ODataQueryOptions>()))
            .ReturnsAsync(response);

        // Act
        var result = await _service.GetByUnitAsync("nonexistent");

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result);
    }

    [Fact]
    public async Task GetByUnitAsync_WithFailureResponse_ReturnsNull()
    {
        // Arrange
        var response = new HttpResponseMessage(HttpStatusCode.InternalServerError);

        _mockODataService.Setup(o => o.GetAsync("Articles", It.IsAny<ODataQueryOptions>()))
            .ReturnsAsync(response);

        _mockErrorService.Setup(e => e.CreateHttpError(It.IsAny<HttpResponseMessage>(), It.IsAny<string>()))
            .Returns(new AppError { Title = "Error", Message = "Error" });

        // Act
        var result = await _service.GetByUnitAsync("pcs");

        // Assert
        Assert.Null(result);
        _mockErrorService.Verify(e => e.HandleError(It.IsAny<AppError>()), Times.Once);
    }

    #endregion

    #region GetByIdAsync Tests

    [Fact]
    public async Task GetByIdAsync_WithValidId_ReturnsArticle()
    {
        // Arrange
        var article = new Article { Code = "ART001", Name = "Test Article", Unit = "pcs", Price = 10m };
        var response = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(
                JsonSerializer.Serialize(article),
                System.Text.Encoding.UTF8,
                "application/json")
        };

        _mockODataService.Setup(o => o.GetByIdAsync("Articles", 1, null))
            .ReturnsAsync(response);

        // Act
        var result = await _service.GetByIdAsync(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("ART001", result.Code);
    }

    [Fact]
    public async Task GetByIdAsync_WithInvalidId_ReturnsNull()
    {
        // Arrange
        var response = new HttpResponseMessage(HttpStatusCode.NotFound);

        _mockODataService.Setup(o => o.GetByIdAsync("Articles", 999, null))
            .ReturnsAsync(response);

        _mockErrorService.Setup(e => e.CreateHttpError(It.IsAny<HttpResponseMessage>(), It.IsAny<string>()))
            .Returns(new AppError { Title = "Error", Message = "Not found" });

        // Act
        var result = await _service.GetByIdAsync(999);

        // Assert
        Assert.Null(result);
    }

    #endregion

    #region Error Handling Tests

    [Fact]
    public async Task SearchAsync_With500Error_CreatesServerError()
    {
        // Arrange
        var response = new HttpResponseMessage(HttpStatusCode.InternalServerError);

        _mockODataService.Setup(o => o.GetAsync("Articles", It.IsAny<ODataQueryOptions>()))
            .ReturnsAsync(response);

        _mockErrorService.Setup(e => e.CreateHttpError(response, "Artikel zoeken mislukt"))
            .Returns(new AppError { Title = "Error", Message = "Error", Type = ErrorType.ServerError });

        // Act
        await _service.SearchAsync("test");

        // Assert
        _mockErrorService.Verify(e => e.CreateHttpError(response, "Artikel zoeken mislukt"), Times.Once);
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
}



