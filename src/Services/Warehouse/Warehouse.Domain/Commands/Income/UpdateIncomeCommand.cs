using Dms.Common.Abstractions.Mediator;
using Dms.Common.Enums;

namespace Dms.Warehouse.Domain.Commands.Income
{
    public sealed record UpdateIncomeCommand(Guid Id,
        DateTimeOffset Date,
        IncomeStatus Status,
        Guid ProductProviderId) : ICommand<Guid>;
}
