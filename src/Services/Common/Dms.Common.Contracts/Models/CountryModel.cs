namespace Dms.Common.Contracts.Models
{
    public record CountryModel : Localizable
    {
        public Guid Id { get; init; }
        public string Code { get; init; }
        public string DigitCode { get; init; }
    }
}
