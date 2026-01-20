using Dms.Common.Abstractions.Mediator;
using Dms.Common.Models;

namespace Dms.Common.Domain.Commands.Region
{
    public sealed record DeleteRegionsCommand(Guid[] Ids) : ICommand<ApiResult<bool>>;

}
