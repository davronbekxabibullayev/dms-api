using Dms.Common.Abstractions.Mediator;

namespace Dms.Clinic.Domain.Commands.ReceptDentalService
{
    public sealed record UpdateReceptDentalServiceCommand(Guid Id, Guid ReceptId, Guid DentalServiceId) : ICommand<Guid>;
}
