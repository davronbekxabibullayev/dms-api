using Dms.Common.Abstractions.Mediator;

namespace Dms.Warehouse.Domain.Commands.Outcome
{
    public sealed record DeleteOutcomeCommand(Guid Id) : ICommand<bool>;
}
