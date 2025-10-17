using System.Net.Http.Json;
using AdventureWorks.Enterprise.WebApp.Models;

namespace AdventureWorks.Enterprise.WebApp.Services;

public interface IEmployeesService
{
    Task<(IEnumerable<EmployeeDto> Items,int Total)> GetAsync(int page,int pageSize,string? search=null,bool onlyActive=false);
    Task<EmployeeDto?> GetByIdAsync(int id);
    Task<EmployeeDto?> CreateAsync(EmployeeCreateModel model);
    Task<bool> UpdateAsync(int id, EmployeeUpdateModel model);
    Task<bool> DeleteAsync(int id);
}

public class EmployeesService : IEmployeesService
{
    private readonly IHttpClientFactory _http;
    public EmployeesService(IHttpClientFactory http)=>_http=http;

    public async Task<(IEnumerable<EmployeeDto> Items,int Total)> GetAsync(int page,int pageSize,string? search=null,bool onlyActive=false)
    {
        var client=_http.CreateClient("Api");
        string baseUrl = onlyActive? "employees/active" : (search!=null? "employees/search?searchTerm="+Uri.EscapeDataString(search) : "employees");
        var sep = baseUrl.Contains('?')? '&':'?';
        var url = baseUrl+$"{sep}page={page}&pageSize={pageSize}";
        var resp=await client.GetAsync(url);
        if(!resp.IsSuccessStatusCode) return (Enumerable.Empty<EmployeeDto>(),0);
        resp.Headers.TryGetValues("X-Total-Count",out var values); var total = values!=null && int.TryParse(values.FirstOrDefault(),out var t)? t:0;
        var data = await resp.Content.ReadFromJsonAsync<List<EmployeeDto>>() ?? new();
        return (data,total);
    }

    public async Task<EmployeeDto?> GetByIdAsync(int id)
    {
        var client=_http.CreateClient("Api");
        return await client.GetFromJsonAsync<EmployeeDto>($"employees/{id}");
    }

    public async Task<EmployeeDto?> CreateAsync(EmployeeCreateModel model)
    {
        var client=_http.CreateClient("Api");
        var resp = await client.PostAsJsonAsync("employees", model);
        if(!resp.IsSuccessStatusCode) return null;
        return await resp.Content.ReadFromJsonAsync<EmployeeDto>();
    }

    public async Task<bool> UpdateAsync(int id, EmployeeUpdateModel model)
    {
        var client=_http.CreateClient("Api");
        var resp = await client.PutAsJsonAsync($"employees/{id}", model);
        return resp.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var client=_http.CreateClient("Api");
        var resp= await client.DeleteAsync($"employees/{id}");
        return resp.IsSuccessStatusCode;
    }
}
