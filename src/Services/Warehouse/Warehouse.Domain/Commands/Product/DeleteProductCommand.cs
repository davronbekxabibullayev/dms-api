using Dms.Common.Abstractions.Mediator;

namespace Dms.Warehouse.Domain.Commands.Product
{
    public sealed record DeleteProductCommand(Guid Id) : ICommand<bool>;
}
