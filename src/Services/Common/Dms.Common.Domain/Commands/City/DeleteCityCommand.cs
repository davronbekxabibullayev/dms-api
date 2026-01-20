using Dms.Common.Abstractions.Mediator;
using Dms.Common.Models;

namespace Dms.Common.Domain.Commands.City
{
    public sealed record DeleteCityCommand(Guid Id) : ICommand<ApiResult<bool>>;
}
