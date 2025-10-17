using System.Net.Http.Json;
using AdventureWorks.Enterprise.WebApp.Models;

namespace AdventureWorks.Enterprise.WebApp.Services;

public interface IReportsService
{
    Task<IEnumerable<LongestTenureEmployeeReport>> GetLongestTenureAsync();
    Task<IEnumerable<TopSellingProductReport>> GetTopSellingProductsAsync(DateTime? start=null,DateTime? end=null);
    Task<IEnumerable<LowInventoryProductReport>> GetLowInventoryAsync(int threshold=10);
    Task<IEnumerable<SalesPerformanceByTerritoryReport>> GetPerformanceByTerritoryAsync(int? year=null);
}

public class ReportsService : IReportsService
{
    private readonly IHttpClientFactory _http; public ReportsService(IHttpClientFactory http)=>_http=http;

    public async Task<IEnumerable<LongestTenureEmployeeReport>> GetLongestTenureAsync(){ var c=_http.CreateClient("Api"); return await c.GetFromJsonAsync<List<LongestTenureEmployeeReport>>("reports/hr/longest-tenure-employees") ?? new(); }
    public async Task<IEnumerable<TopSellingProductReport>> GetTopSellingProductsAsync(DateTime? start=null,DateTime? end=null){ var c=_http.CreateClient("Api"); string url="reports/sales/top-selling-products"; if(start!=null||end!=null){ var qs=new List<string>(); if(start!=null) qs.Add("startDate="+start.Value.ToString("o")); if(end!=null) qs.Add("endDate="+end.Value.ToString("o")); url+="?"+string.Join('&',qs); } return await c.GetFromJsonAsync<List<TopSellingProductReport>>(url)?? new(); }
    public async Task<IEnumerable<LowInventoryProductReport>> GetLowInventoryAsync(int threshold=10){ var c=_http.CreateClient("Api"); return await c.GetFromJsonAsync<List<LowInventoryProductReport>>($"reports/production/low-inventory-products?threshold={threshold}")?? new(); }
    public async Task<IEnumerable<SalesPerformanceByTerritoryReport>> GetPerformanceByTerritoryAsync(int? year=null){ var c=_http.CreateClient("Api"); string url="reports/sales/performance-by-territory"; if(year!=null) url+=$"?year={year}"; return await c.GetFromJsonAsync<List<SalesPerformanceByTerritoryReport>>(url)?? new(); }
}
