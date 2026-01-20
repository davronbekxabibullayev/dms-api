using Dms.Common.Abstractions.Mediator;
using Dms.Common.Enums;

namespace Dms.Warehouse.Domain.Commands.Income
{
    public sealed record CreateIncomeCommand(DateTimeOffset Date,
        IncomeStatus Status,
        Guid ProductProviderId) : ICommand<Guid>;
}
