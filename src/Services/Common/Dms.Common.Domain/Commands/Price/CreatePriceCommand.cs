using Dms.Common.Abstractions.Mediator;

namespace Dms.Common.Domain.Commands.Price
{
    public sealed record CreatePriceCommand : ICommand<Guid>
    {
        public DateTimeOffset FromDate { get; init; }
        public double Amount { get; init; }
        public Guid DentalServiceId { get; init; }
    }
}
