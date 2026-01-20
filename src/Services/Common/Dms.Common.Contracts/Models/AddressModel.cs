namespace Dms.Common.Contracts.Models
{
    public record AddressModel : Localizable
    {
        public Guid Id { get; init; }
        public Guid CityId { get; init; }
        public string AddressLine1 { get; init; }
        public string AddressLine2 { get; init; }
    }
}
