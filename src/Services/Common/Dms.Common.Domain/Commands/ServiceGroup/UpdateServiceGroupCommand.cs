using Dms.Common.Abstractions.Mediator;
using Dms.Common.Contracts.Requests.ServiceGroup;

namespace Dms.Common.Domain.Commands.ServiceCategory
{
    public sealed record UpdateServiceGroupCommand(UpdateServiceGroupRequest Model) : ICommand<Guid>;
}
