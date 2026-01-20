using Dms.Common.Abstractions.Mediator;
using Dms.Common.Models;

namespace Dms.Common.Domain.Commands.Diagnose
{
    public sealed record DeleteDiagnoseCommand(Guid Id) : ICommand<ApiResult<bool>>;
}
