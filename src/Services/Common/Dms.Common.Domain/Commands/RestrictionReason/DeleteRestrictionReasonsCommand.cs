using Dms.Common.Abstractions.Mediator;
using Dms.Common.Models;

namespace Dms.Common.Domain.Commands.RestrictionReason
{
    public record DeleteRestrictionReasonsCommand (Guid[] Ids) : ICommand<ApiResult<bool>>;
}
