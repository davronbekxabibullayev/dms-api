using Dms.Common.Abstractions.Mediator;
using Dms.Common.Models;

namespace Dms.Common.Domain.Commands.ServiceCategory
{
    public sealed record DeleteServiceCategoriesCommand(Guid[] Ids) : ICommand<ApiResult<bool>>;
}
