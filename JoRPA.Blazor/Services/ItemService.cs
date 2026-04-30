namespace JoRPA.Blazor.Services;
using JoRPA.Blazor.Models;
using JoRPA.Blazor.Models.DTOs;
using JoRPA.Blazor.Services.Base;
using JoRPA.Blazor.Services.Interfaces;
using JoRPA.Blazor.Services.Mappers;

/// <summary>
/// Service for Item operations
/// Returns DTOs to frontend (not raw API entities)
/// </summary>
public sealed class ItemService : BaseEntityService<Item>
{
    public ItemService(IODataService oDataService, IErrorService errorService)
        : base(oDataService, errorService, "Item")
    {
    }

    /// <summary>
    /// Get all items as DTOs
    /// </summary>
    public async Task<List<ItemDto>?> GetAllItemsAsync()
    {
        var items = await GetAllAsync();
        return items?.ToDto();
    }

    /// <summary>
    /// Get installation stock items as DTOs
    /// </summary>
    public async Task<List<ItemDto>?> GetInstallationStockDtoAsync()
    {
        var items = await GetInstallationStockAsync();
        return items?.ToDto();
    }

    /// <summary>
    /// Get all installation stock items (Internal - returns entities)
    /// </summary>
    public async Task<List<Item>?> GetInstallationStockAsync()
    {
        try
        {
            var options = new ODataQueryOptions
            {
                Filter = "IsInstallationStock eq true"
            };

            var response = await ODataService.GetAsync(EntitySet, options);

            if (response?.IsSuccessStatusCode == true)
            {
                var content = await response.Content.ReadAsStringAsync();
                var json = System.Text.Json.JsonSerializer.Deserialize<ODataResponse<Item>>(
                    content,
                    new System.Text.Json.JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true,
                        Converters = { new System.Text.Json.Serialization.JsonStringEnumConverter() }
                    }
                );
                return json?.Value;
            }

            if (response != null)
            {
                ErrorService.HandleError(ErrorService.CreateHttpError(response, "Fout bij ophalen installatievoorraden"));
            }
            return null;
        }
        catch (Exception ex)
        {
            ErrorService.HandleError(ErrorService.CreateExceptionError(ex, "Fout bij ophalen installatievoorraden"));
            return null;
        }
    }
}

