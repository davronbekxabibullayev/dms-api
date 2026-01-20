using Dms.Common.Abstractions.Mediator;

namespace Dms.Warehouse.Domain.Commands.Warehouse
{
    public sealed record DeleteWarehouseCommand(Guid Id) : ICommand<bool>;
}
