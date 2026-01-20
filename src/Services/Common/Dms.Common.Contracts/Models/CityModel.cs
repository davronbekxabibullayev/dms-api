namespace Dms.Common.Contracts.Models
{
    public record CityModel : Localizable
    {
        public Guid Id { get; init; }
        public string Code { get; init; }
        public string DigitCode { get; init; }
        public string RegionId { get; init; }
        public RegionModel Region { get; init; }
    }
}

