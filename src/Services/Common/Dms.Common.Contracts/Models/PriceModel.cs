namespace Dms.Common.Contracts.Models
{
    public record PriceModel
    {
        public Guid Id { get; init; }
        public DateTimeOffset FromDate { get; init; }
        public double Amount { get; init; }
        public Guid DentalServiceId { get; init; }
    }
}
