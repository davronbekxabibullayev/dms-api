using Dms.Common.Abstractions.Mediator;
using Dms.Common.Models;

namespace Dms.Common.Domain.Commands.Country
{
    public sealed record DeleteCountriesCommand(Guid[] Ids) : ICommand<ApiResult<bool>>;
}
