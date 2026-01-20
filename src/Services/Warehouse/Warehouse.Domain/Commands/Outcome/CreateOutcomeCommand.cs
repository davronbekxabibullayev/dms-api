using Dms.Common.Abstractions.Mediator;
using Dms.Common.Enums;

namespace Dms.Warehouse.Domain.Commands.Outcome
{
    public sealed record CreateOutcomeCommand(DateTimeOffset Date,
        IncomeStatus Status) : ICommand<Guid>;
}
