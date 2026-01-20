using Dms.Common.Abstractions.Mediator;
using Dms.Common.Models;

namespace Dms.Common.Domain.Commands.Region
{
    public sealed record DeleteRegionCommand(Guid Id) : ICommand<ApiResult<bool>>
    {
    }
}
