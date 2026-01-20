using Dms.Common.Abstractions.Mediator;
using Dms.Common.Models;

namespace Dms.Common.Domain.Commands.Profession
{
    public sealed record DeleteProfessionsCommand(Guid[] Ids) : ICommand<ApiResult<bool>>;
}
