using Dms.Common.Abstractions.Mediator;
using Dms.Common.Models;

namespace Dms.Common.Domain.Commands.ServiceGroup
{
    public sealed record DeleteServiceGroupsCommand(Guid[] Ids) : ICommand<ApiResult<bool>>;
}
