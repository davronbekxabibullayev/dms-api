using Dms.Common.Abstractions.Mediator;
using Dms.Common.Models;

namespace Dms.Common.Domain.Commands.Price
{
    public sealed record DeletePriceCommand(Guid Id) : ICommand<ApiResult<bool>>;
}
