using Dms.Common.Abstractions.Mediator;

namespace Dms.Common.Domain.Commands.ServiceGroup
{
    public sealed record DeleteServiceGroupCommand(Guid Id) : ICommand<bool>
    {
    }
}
