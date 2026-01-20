using Dms.Common.Abstractions.Mediator;

namespace Dms.Clinic.Domain.Commands.ReceptDentalService
{
    public sealed record DeleteReceptDentalServiceCommand(Guid Id) : ICommand<Guid>;
}
