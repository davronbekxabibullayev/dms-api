using Dms.Common.Abstractions.Mediator;
using Dms.Common.Models;

namespace Dms.Common.Domain.Commands.Specialization
{
    public sealed record DeleteSpecializationCommand(Guid Id) : ICommand<ApiResult<bool>>
    {
    }
}
