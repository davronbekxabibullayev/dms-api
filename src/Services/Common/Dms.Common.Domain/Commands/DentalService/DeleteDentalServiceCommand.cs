using Dms.Common.Abstractions.Mediator;

namespace Dms.Common.Domain.Commands.DentalService
{
    public sealed record DeleteDentalServiceCommand(Guid Id) : ICommand<bool>
    {
    }
}
