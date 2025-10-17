using System.Net.Http.Json;
using AdventureWorks.Enterprise.WebApp.Models;

namespace AdventureWorks.Enterprise.WebApp.Services;

public interface IDepartmentsService
{
    Task<(IEnumerable<DepartmentDto> Items,int Total)> GetAsync(int page,int pageSize,string? search=null);
    Task<DepartmentDto?> CreateAsync(DepartmentCreateModel model);
    Task<bool> UpdateAsync(short id, DepartmentCreateModel model);
    Task<bool> DeleteAsync(short id);
}

public class DepartmentsService : IDepartmentsService
{
    private readonly IHttpClientFactory _http;
    public DepartmentsService(IHttpClientFactory http)=>_http=http;

    public async Task<(IEnumerable<DepartmentDto> Items,int Total)> GetAsync(int page,int pageSize,string? search=null)
    {
        var client=_http.CreateClient("Api");
        var url = search!=null? $"departments/search?searchTerm={Uri.EscapeDataString(search)}" : "departments";
        var sep = url.Contains('?')?'&':'?';
        url += $"{sep}page={page}&pageSize={pageSize}";
        var resp = await client.GetAsync(url);
        if(!resp.IsSuccessStatusCode) return (Enumerable.Empty<DepartmentDto>(),0);
        resp.Headers.TryGetValues("X-Total-Count",out var values); var total = values!=null && int.TryParse(values.FirstOrDefault(),out var t)? t:0;
        var data = await resp.Content.ReadFromJsonAsync<List<DepartmentDto>>() ?? new();
        return (data,total);
    }

    public async Task<DepartmentDto?> CreateAsync(DepartmentCreateModel model){ var c=_http.CreateClient("Api"); var r= await c.PostAsJsonAsync("departments", model); if(!r.IsSuccessStatusCode) return null; return await r.Content.ReadFromJsonAsync<DepartmentDto>(); }
    public async Task<bool> UpdateAsync(short id, DepartmentCreateModel model){ var c=_http.CreateClient("Api"); var r= await c.PutAsJsonAsync($"departments/{id}", model); return r.IsSuccessStatusCode; }
    public async Task<bool> DeleteAsync(short id){ var c=_http.CreateClient("Api"); var r= await c.DeleteAsync($"departments/{id}"); return r.IsSuccessStatusCode; }
}
