using AdventureWorks.Enterprise.WebApp.Models;
using System.Net.Http.Json;

namespace AdventureWorks.Enterprise.WebApp.Services;

public interface IPersonsService
{
    Task<IEnumerable<PersonDto>> SearchAsync(string term, CancellationToken cancellationToken = default);
    Task<PersonDto?> CreateAsync(PersonCreateModel model, CancellationToken cancellationToken = default);
}

public class PersonsService : IPersonsService
{
    private readonly IHttpClientFactory _http;
    public PersonsService(IHttpClientFactory http)=>_http=http;

    private static void BuildFullName(IEnumerable<PersonDto> people)
    {
        foreach(var p in people)
        {
            if(string.IsNullOrWhiteSpace(p.FullName) && !string.IsNullOrWhiteSpace(p.FirstName))
                p.FullName = string.Join(" ", new[]{p.FirstName,p.MiddleName,p.LastName}.Where(s=>!string.IsNullOrWhiteSpace(s))); 
        }
    }

    public async Task<IEnumerable<PersonDto>> SearchAsync(string term, CancellationToken cancellationToken = default)
    {
        if(string.IsNullOrWhiteSpace(term)) return Enumerable.Empty<PersonDto>();
        var c=_http.CreateClient("Api");
        using var resp = await c.GetAsync($"persons/search?term={Uri.EscapeDataString(term)}", cancellationToken);
        if(!resp.IsSuccessStatusCode) return Enumerable.Empty<PersonDto>();
        var data = await resp.Content.ReadFromJsonAsync<List<PersonDto>>(cancellationToken: cancellationToken) ?? new();
        BuildFullName(data);
        return data.OrderBy(p=>p.FullName).Take(20); // limitar
    }

    public async Task<PersonDto?> CreateAsync(PersonCreateModel model, CancellationToken cancellationToken = default)
    {
        var c = _http.CreateClient("Api");
        
        // Mapear PersonCreateModel al DTO que espera el backend
        var personCreateDto = new
        {
            PersonType = model.PersonType,
            NameStyle = model.NameStyle,
            Title = model.Title,
            FirstName = model.FirstName,
            MiddleName = model.MiddleName,
            LastName = model.LastName,
            Suffix = model.Suffix,
            EmailPromotion = model.EmailPromotion,
            AdditionalContactInfo = model.AdditionalContactInfo,
            Demographics = model.Demographics
        };

        using var resp = await c.PostAsJsonAsync("persons", personCreateDto, cancellationToken);
        if (!resp.IsSuccessStatusCode) 
        {
            // Log del error para debugging
            var errorContent = await resp.Content.ReadAsStringAsync(cancellationToken);
            throw new HttpRequestException($"Error creating person: {resp.StatusCode} - {errorContent}");
        }

        // El backend ahora devuelve Person2Dto, necesitamos mapear a PersonDto
        var created = await resp.Content.ReadFromJsonAsync<PersonResponse>(cancellationToken: cancellationToken);
        if (created != null)
        {
            var personDto = new PersonDto
            {
                BusinessEntityId = created.BusinessEntityID,
                FirstName = created.FirstName,
                LastName = created.LastName,
                MiddleName = null // Person2Dto no incluye MiddleName
            };
            
            BuildFullName(new[] { personDto });
            return personDto;
        }
        return null;
    }

    // DTO interno para mapear la respuesta del backend
    private class PersonResponse
    {
        public int BusinessEntityID { get; set; }
        public string PersonType { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public int EmailPromotion { get; set; }
    }
}
