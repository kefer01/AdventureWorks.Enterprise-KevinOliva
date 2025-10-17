using System.Net.Http.Json;
using AdventureWorks.Enterprise.WebApp.Models;

namespace AdventureWorks.Enterprise.WebApp.Services;

public interface IWorkOrdersService
{
    Task<(IEnumerable<WorkOrderDto> Items,int Total)> GetAsync(int page,int pageSize,bool onlyActive=false,int? productId=null);
    Task<WorkOrderDto?> CreateAsync(WorkOrderCreateModel model);
    Task<bool> UpdateAsync(int id, WorkOrderUpdateModel model);
    Task<bool> DeleteAsync(int id);
}

public class WorkOrdersService : IWorkOrdersService
{
    private readonly IHttpClientFactory _http; public WorkOrdersService(IHttpClientFactory http)=>_http=http;
    public async Task<(IEnumerable<WorkOrderDto> Items,int Total)> GetAsync(int page,int pageSize,bool onlyActive=false,int? productId=null)
    {
        var client=_http.CreateClient("Api");
        string baseUrl = onlyActive? "workorders/active" : productId!=null? $"workorders/by-product/{productId}" : "workorders";
        var sep = baseUrl.Contains('?')?'&':'?';
        var url= baseUrl+$"{sep}page={page}&pageSize={pageSize}";
        var resp= await client.GetAsync(url);
        if(!resp.IsSuccessStatusCode) return (Enumerable.Empty<WorkOrderDto>(),0);
        resp.Headers.TryGetValues("X-Total-Count",out var values); var total= values!=null && int.TryParse(values.FirstOrDefault(),out var t)? t:0;
        var list = await resp.Content.ReadFromJsonAsync<List<WorkOrderDto>>() ?? new();
        return (list,total);
    }

    public async Task<WorkOrderDto?> CreateAsync(WorkOrderCreateModel model){ var c=_http.CreateClient("Api"); var r= await c.PostAsJsonAsync("workorders", model); if(!r.IsSuccessStatusCode) return null; return await r.Content.ReadFromJsonAsync<WorkOrderDto>(); }
    public async Task<bool> UpdateAsync(int id, WorkOrderUpdateModel model){ var c=_http.CreateClient("Api"); var r= await c.PutAsJsonAsync($"workorders/{id}", model); return r.IsSuccessStatusCode; }
    public async Task<bool> DeleteAsync(int id){ var c=_http.CreateClient("Api"); var r= await c.DeleteAsync($"workorders/{id}"); return r.IsSuccessStatusCode; }
}
