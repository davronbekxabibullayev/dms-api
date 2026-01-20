using Dms.Common.Abstractions.Mediator;

namespace Dms.Common.Domain.Commands.Price
{
    public sealed record UpdatePriceCommand : ICommand<Guid>
    {
        public Guid Id { get; init; }
        public DateTimeOffset FromDate { get; init; }
        public double Amount { get; init; }
        public Guid DentalServiceId { get; init; }
    }
}
