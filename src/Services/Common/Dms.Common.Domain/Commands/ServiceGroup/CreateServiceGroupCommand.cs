using Dms.Common.Abstractions.Mediator;
using Dms.Common.Contracts.Requests.ServiceGroup;

namespace Dms.Common.Domain.Commands.ServiceGroup
{
    public sealed record CreateServiceGroupCommand(CreateServiceGroupRequest Model) : ICommand<Guid>;
}
