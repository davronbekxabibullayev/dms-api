using Dms.Common.Abstractions.Mediator;
using Dms.Common.Models;

namespace Dms.Common.Domain.Commands.DentalService
{
    public sealed record DeleteDentalServicesCommand(Guid[] Ids) : ICommand<ApiResult<bool>>;
}
