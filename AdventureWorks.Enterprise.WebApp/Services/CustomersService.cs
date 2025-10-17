using AdventureWorks.Enterprise.WebApp.Models;
using System.Net.Http.Json;
using System.Text.Json;

namespace AdventureWorks.Enterprise.WebApp.Services;

public interface ICustomersService
{
    Task<(IEnumerable<CustomerDto> Items,int Total)> GetAsync(int page,int pageSize,string? search=null);
    Task<CustomerDto?> CreateAsync(CustomerCreateModel model);
    Task<bool> UpdateAsync(int id, CustomerUpdateModel model);
    Task<bool> DeleteAsync(int id);
}

public class CustomersService : ICustomersService
{
    private readonly IHttpClientFactory _httpClientFactory;
    public CustomersService(IHttpClientFactory httpClientFactory) => _httpClientFactory = httpClientFactory;

    public async Task<(IEnumerable<CustomerDto> Items,int Total)> GetAsync(int page,int pageSize,string? search=null)
    {
        var client = _httpClientFactory.CreateClient("Api");
        var url = "customers?page="+page+"&pageSize="+pageSize; // TODO search support
        var response = await client.GetAsync(url);
        if(!response.IsSuccessStatusCode) return (Enumerable.Empty<CustomerDto>(),0);
        response.Headers.TryGetValues("X-Total-Count",out var values);
        var total = values!=null && int.TryParse(values.FirstOrDefault(),out var t)? t:0;
        var data = await response.Content.ReadFromJsonAsync<List<CustomerDto>>() ?? new();
        return (data,total);
    }

    public async Task<CustomerDto?> CreateAsync(CustomerCreateModel model)
    {
        var client = _httpClientFactory.CreateClient("Api");
        var resp = await client.PostAsJsonAsync("customers", model);
        if(!resp.IsSuccessStatusCode) return null;
        return await resp.Content.ReadFromJsonAsync<CustomerDto>();
    }

    public async Task<bool> UpdateAsync(int id, CustomerUpdateModel model)
    {
        var client = _httpClientFactory.CreateClient("Api");
        var resp = await client.PutAsJsonAsync($"customers/{id}", model);
        return resp.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var client = _httpClientFactory.CreateClient("Api");
        var resp = await client.DeleteAsync($"customers/{id}");
        return resp.IsSuccessStatusCode;
    }
}
