namespace AdventureWorks.Enterprise.WebApp.Models;

public class PersonCreateModel
{
    public string PersonType { get; set; } = "IN"; // Individual
    public bool NameStyle { get; set; } = false;
    public string? Title { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string? MiddleName { get; set; }
    public string LastName { get; set; } = string.Empty;
    public string? Suffix { get; set; }
    public int EmailPromotion { get; set; } = 0;
    public string? AdditionalContactInfo { get; set; }
    public string? Demographics { get; set; }
}