using System;
using AdventureWorks.Enterprise.WebApp.Data;
using AdventureWorks.Enterprise.WebApp.Services;

var builder = WebApplication.CreateBuilder(args);

// API configuration
var apiBaseUrl = builder.Configuration["Api:BaseUrl"] ?? "https://localhost:7054/api/";
if (!apiBaseUrl.EndsWith("/")) apiBaseUrl += "/";
var apiKey = builder.Configuration["ApiKeySettings:ApiKey"] ?? "OLIVA-56289027";

// Core services
builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();
builder.Services.AddSingleton<WeatherForecastService>();

builder.Services.AddHttpClient("Api", client =>
{
    client.BaseAddress = new Uri(apiBaseUrl);
    client.DefaultRequestHeaders.Add("X-API-Key", apiKey);
});

// Domain services
builder.Services.AddScoped<IProductsService, ProductsService>();
builder.Services.AddScoped<ICustomersService, CustomersService>();
builder.Services.AddScoped<ISalesOrdersService, SalesOrdersService>();
builder.Services.AddScoped<IEmployeesService, EmployeesService>();
builder.Services.AddScoped<IDepartmentsService, DepartmentsService>();
builder.Services.AddScoped<IWorkOrdersService, WorkOrdersService>();
builder.Services.AddScoped<IReportsService, ReportsService>();
builder.Services.AddScoped<IPersonsService, PersonsService>();
builder.Services.AddSingleton<IToastService, ToastService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.MapBlazorHub();
app.MapFallbackToPage("/_Host");

app.Run();
