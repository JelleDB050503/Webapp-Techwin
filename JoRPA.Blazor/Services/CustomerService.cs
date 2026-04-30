namespace JoRPA.Blazor.Services;
using JoRPA.Blazor.Models;
using JoRPA.Blazor.Models.DTOs;
using JoRPA.Blazor.Services.Base;
using JoRPA.Blazor.Services.Interfaces;
using JoRPA.Blazor.Services.Mappers;

/// <summary>
/// Service for Customer operations
/// Returns DTOs to frontend (not raw API entities)
/// </summary>
public sealed class CustomerService : BaseEntityService<Customer>
{
    public CustomerService(IODataService oDataService, IErrorService errorService)
        : base(oDataService, errorService, "Customers")
    {
    }

    /// <summary>
    /// Get all customers as DTOs
    /// </summary>
    public async Task<List<CustomerDto>?> GetAllCustomersAsync()
    {
        var customers = await GetAllAsync();
        return customers?.ToDto();
    }

    /// <summary>
    /// Get customer by ID as DTO
    /// </summary>
    public async Task<CustomerDto?> GetCustomerDtoByIdAsync(int id)
    {
        var customer = await GetByIdAsync(id);
        return customer?.ToDto();
    }
}
