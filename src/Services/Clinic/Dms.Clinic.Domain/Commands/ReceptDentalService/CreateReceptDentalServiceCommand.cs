using Dms.Common.Abstractions.Mediator;

namespace Dms.Clinic.Domain.Commands.ReceptDentalService
{
    public sealed record CreateReceptDentalServiceCommand : ICommand<Guid>
    {
        public Guid ReceptId { get; init; }
        public Guid DentalServiceId { get; init; }

    }
}
