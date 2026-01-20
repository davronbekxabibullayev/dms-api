using Dms.Common.Abstractions.Mediator;
using Dms.Common.Models;

namespace Dms.Common.Domain.Commands.City
{
    public sealed record DeleteCitiesCommand(Guid[] Ids) : ICommand<ApiResult<bool>>;
}
