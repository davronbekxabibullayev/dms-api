using Dms.Common.Abstractions.Mediator;

namespace Dms.Warehouse.Domain.Commands.IncomeItem
{
    public sealed record DeleteIncomeItemCommand(Guid Id) : ICommand<bool>;
}
