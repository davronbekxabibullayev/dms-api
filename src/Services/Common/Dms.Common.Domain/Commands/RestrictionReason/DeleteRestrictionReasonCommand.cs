using Dms.Common.Abstractions.Mediator;
using Dms.Common.Models;

namespace Dms.Common.Domain.Commands.RestrictionReason
{
    public record DeleteRestrictionReasonCommand(Guid Id) : ICommand<ApiResult<bool>>;
}
