using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;
using JoRPA.Blazor.Models;
using JoRPA.Blazor.Services;
using JoRPA.Blazor.Services.Interfaces;
using Moq;
using Xunit;

namespace JoRPA.Blazor.Tests.Services;

/// <summary>
/// Unittests voor CustomerService
/// Test klantenbeheer - CRUD operaties via BaseEntityService
/// </summary>
public class CustomerServiceTests
{
    private readonly Mock<IODataService> _mockODataService;
    private readonly Mock<IErrorService> _mockErrorService;
    private readonly CustomerService _service;

    public CustomerServiceTests()
    {
        _mockODataService = new Mock<IODataService>(MockBehavior.Loose);
        _mockErrorService = new Mock<IErrorService>(MockBehavior.Loose);
        _service = new CustomerService(_mockODataService.Object, _mockErrorService.Object);
    }

    [Fact]
    public async Task GetAllAsync_WithValidResponse_ReturnsAllCustomers()
    {
        // Arrange
        var customers = new List<Customer>
        {
            new() { Id = 1, Name = "Customer A", Address = "Street 1", Email1 = "a@test.com" },
            new() { Id = 2, Name = "Customer B", Address = "Street 2", Email1 = "b@test.com" }
        };

        var response = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(
                JsonSerializer.Serialize(new JoRPA.Blazor.Models.ODataResponse<Customer> { Value = customers }),
                System.Text.Encoding.UTF8,
                new MediaTypeHeaderValue("application/json"))
        };

        _mockODataService.Setup(o => o.GetAsync("Customers", null))
            .ReturnsAsync(response);

        // Act
        var result = await _service.GetAllAsync();

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.Count);
        Assert.Equal("Customer A", result[0].Name);
    }

    [Fact]
    public async Task GetByIdAsync_WithValidId_ReturnsCustomer()
    {
        // Arrange
        var customer = new Customer { Id = 1, Name = "Customer A", Address = "Street 1", Email1 = "a@test.com" };
        var response = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(
                JsonSerializer.Serialize(customer),
                System.Text.Encoding.UTF8,
                new MediaTypeHeaderValue("application/json"))
        };

        _mockODataService.Setup(o => o.GetByIdAsync("Customers", 1, null))
            .ReturnsAsync(response);

        // Act
        var result = await _service.GetByIdAsync(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Customer A", result.Name);
    }

    [Fact]
    public void Constructor_WithValidDependencies_Succeeds()
    {
        // Act & Assert
        Assert.NotNull(_service);
    }
}

