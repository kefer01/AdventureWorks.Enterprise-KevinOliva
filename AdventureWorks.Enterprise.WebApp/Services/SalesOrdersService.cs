using AdventureWorks.Enterprise.WebApp.Models;
using System.Net.Http.Json;

namespace AdventureWorks.Enterprise.WebApp.Services;

public interface ISalesOrdersService
{
    Task<(IEnumerable<SalesOrderCompositeDto> Items,int Total)> GetAsync(int page,int pageSize,bool includeDetails=false);
    Task<SalesOrderCompositeDto?> GetByIdAsync(int id);
    Task<SalesOrderHeaderDto?> CreateAsync(SalesOrderHeaderDto header);
    Task<SalesOrderCompositeDto?> CreateWithDetailsAsync(SalesOrderCompositeCreateDto order);
    Task<bool> UpdateAsync(int id, SalesOrderHeaderDto header);
    Task<bool> DeleteAsync(int id);
    Task<IEnumerable<CustomerBasicDto>> SearchCustomersAsync(string term, CancellationToken token = default);
}

public class SalesOrdersService : ISalesOrdersService
{
    private readonly IHttpClientFactory _httpClientFactory;
    public SalesOrdersService(IHttpClientFactory httpClientFactory)=>_httpClientFactory=httpClientFactory;

    public async Task<(IEnumerable<SalesOrderCompositeDto> Items,int Total)> GetAsync(int page,int pageSize,bool includeDetails=false)
    {
        var client=_httpClientFactory.CreateClient("Api");
        var url="salesorders?page="+page+"&pageSize="+pageSize+"&includeDetails="+includeDetails.ToString().ToLower();
        var resp=await client.GetAsync(url);
        if(!resp.IsSuccessStatusCode) return (Enumerable.Empty<SalesOrderCompositeDto>(),0);
        resp.Headers.TryGetValues("X-Total-Count",out var values);
        var total= values!=null && int.TryParse(values.FirstOrDefault(),out var t)? t:0;
        var data=await resp.Content.ReadFromJsonAsync<List<SalesOrderCompositeDto>>()?? new();
        return (data,total);
    }

    public async Task<SalesOrderCompositeDto?> GetByIdAsync(int id)
    {
        var client=_httpClientFactory.CreateClient("Api");
        return await client.GetFromJsonAsync<SalesOrderCompositeDto>("salesorders/"+id);
    }

    public async Task<SalesOrderHeaderDto?> CreateAsync(SalesOrderHeaderDto header)
    {
        var client=_httpClientFactory.CreateClient("Api");
        var resp= await client.PostAsJsonAsync("salesorders", header);
        if(!resp.IsSuccessStatusCode) return null;
        return await resp.Content.ReadFromJsonAsync<SalesOrderHeaderDto>();
    }

    public async Task<SalesOrderCompositeDto?> CreateWithDetailsAsync(SalesOrderCompositeCreateDto order)
    {
        var client=_httpClientFactory.CreateClient("Api");
        var resp= await client.PostAsJsonAsync("salesorders/with-details", order);
        if(!resp.IsSuccessStatusCode) return null;
        return await resp.Content.ReadFromJsonAsync<SalesOrderCompositeDto>();
    }

    public async Task<bool> UpdateAsync(int id, SalesOrderHeaderDto header)
    {
        var client=_httpClientFactory.CreateClient("Api");
        var resp= await client.PutAsJsonAsync($"salesorders/{id}", header);
        return resp.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var client=_httpClientFactory.CreateClient("Api");
        var resp= await client.DeleteAsync($"salesorders/{id}");
        return resp.IsSuccessStatusCode;
    }

    public async Task<IEnumerable<CustomerBasicDto>> SearchCustomersAsync(string term, CancellationToken token = default)
    {
        var client=_httpClientFactory.CreateClient("Api");
        try
        {
            var resp = await client.GetAsync($"salesorders/customers/search?term={Uri.EscapeDataString(term)}", token);
            if(!resp.IsSuccessStatusCode) return Enumerable.Empty<CustomerBasicDto>();
            return await resp.Content.ReadFromJsonAsync<List<CustomerBasicDto>>(cancellationToken: token) ?? new List<CustomerBasicDto>();
        }
        catch (OperationCanceledException)
        {
            return Enumerable.Empty<CustomerBasicDto>();
        }
    }
}
