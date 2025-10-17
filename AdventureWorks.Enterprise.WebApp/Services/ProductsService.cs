using AdventureWorks.Enterprise.WebApp.Models;
using System.Net.Http.Json;
using System.Text.Json;

namespace AdventureWorks.Enterprise.WebApp.Services;

public interface IProductsService
{
    Task<(IEnumerable<ProductDto> Items,int Total)> GetAsync(int page,int pageSize,string? search=null);
    Task<ProductDto?> CreateAsync(ProductCreateModel model);
    Task<bool> UpdateAsync(int id, ProductUpdateModel model);
    Task<bool> DeleteAsync(int id);
}

public class ProductsService : IProductsService
{
    private readonly IHttpClientFactory _httpClientFactory;
    public ProductsService(IHttpClientFactory httpClientFactory) => _httpClientFactory = httpClientFactory;

    public async Task<(IEnumerable<ProductDto> Items,int Total)> GetAsync(int page,int pageSize,string? search=null)
    {
        var client = _httpClientFactory.CreateClient("Api");
        var url = search==null? $"products?page={page}&pageSize={pageSize}" : $"products/search?searchTerm={Uri.EscapeDataString(search)}&page={page}&pageSize={pageSize}";
        var response = await client.GetAsync(url);
        if(!response.IsSuccessStatusCode) return (Enumerable.Empty<ProductDto>(),0);
        response.Headers.TryGetValues("X-Total-Count",out var values);
        var total = values!=null && int.TryParse(values.FirstOrDefault(),out var t)? t:0;
        var data = await response.Content.ReadFromJsonAsync<List<ProductDto>>() ?? new();
        return (data,total);
    }

    public async Task<ProductDto?> CreateAsync(ProductCreateModel model)
    {
        var client = _httpClientFactory.CreateClient("Api");
        var response = await client.PostAsJsonAsync("products", model);
        if(!response.IsSuccessStatusCode) return null;
        using var stream = await response.Content.ReadAsStreamAsync();
        using var doc = await JsonDocument.ParseAsync(stream);
        var root = doc.RootElement;
        return new ProductDto
        {
            ProductId = root.GetProperty("productId").GetInt32(),
            Name = root.GetProperty("name").GetString() ?? string.Empty,
            ProductNumber = root.GetProperty("productNumber").GetString(),
            Color = root.TryGetProperty("color", out var colorEl) ? colorEl.GetString() : null,
            ListPrice = root.TryGetProperty("listPrice", out var lp) ? lp.GetDecimal() : 0m,
            ProductSubcategoryName = null
        };
    }

    public async Task<bool> UpdateAsync(int id, ProductUpdateModel model)
    {
        var client = _httpClientFactory.CreateClient("Api");
        var response = await client.PutAsJsonAsync($"products/{id}", model);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var client = _httpClientFactory.CreateClient("Api");
        var response = await client.DeleteAsync($"products/{id}");
        return response.IsSuccessStatusCode;
    }
}
