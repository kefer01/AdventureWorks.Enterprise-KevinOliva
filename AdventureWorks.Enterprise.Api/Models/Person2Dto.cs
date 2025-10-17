namespace AdventureWorks.Enterprise.Api.Models
{
    public class Person2Dto
    {
        public int BusinessEntityID { get; set; }
        public string PersonType { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public int EmailPromotion { get; set; }
    }
}
