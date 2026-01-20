using Dms.Common.Abstractions.Mediator;

namespace Dms.Warehouse.Domain.Commands.Income
{
    public sealed record DeleteIncomeCommand(Guid Id) : ICommand<bool>;
}
