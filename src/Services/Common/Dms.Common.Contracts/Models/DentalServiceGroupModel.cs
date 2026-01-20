namespace Dms.Common.Contracts.Models
{
    public record DentalServiceGroupModel
    {
        public Guid Id { get; init; }
        public Guid DentalServiceId { get; init; }
        public Guid ServiceGroupId { get; init; }
    }
}
