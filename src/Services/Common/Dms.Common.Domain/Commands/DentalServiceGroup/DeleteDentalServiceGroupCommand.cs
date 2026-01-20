using Dms.Common.Abstractions.Mediator;

namespace Dms.Common.Domain.Commands.DentalServiceGroup
{
    public sealed record DeleteDentalServiceGroupCommand(Guid Id) : ICommand<bool>
    {
    }
}
