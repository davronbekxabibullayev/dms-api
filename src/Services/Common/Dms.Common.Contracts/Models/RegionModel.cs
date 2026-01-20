namespace Dms.Common.Contracts.Models
{
    public record RegionModel : Localizable
    {
        public Guid Id { get; init; }
        public Guid CountryId { get; init; }
        public string Code { get; init; }
        public string DigitCode { get; init; }
        public CountryModel Country { get; init; }
    }
}
