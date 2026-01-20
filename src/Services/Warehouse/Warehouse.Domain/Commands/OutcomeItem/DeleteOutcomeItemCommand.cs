using Dms.Common.Abstractions.Mediator;

namespace Dms.Warehouse.Domain.Commands.OutcomeItem
{
    public sealed record DeleteOutcomeItemCommand(Guid Id) : ICommand<bool>;
}
