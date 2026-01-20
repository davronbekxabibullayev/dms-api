using Dms.Common.Abstractions.Mediator;
using Dms.Common.Models;

namespace Dms.Common.Domain.Commands.Specialization
{
    public sealed record DeleteSpecializationsCommand(Guid[] Ids) : ICommand<ApiResult<bool>>;
}
