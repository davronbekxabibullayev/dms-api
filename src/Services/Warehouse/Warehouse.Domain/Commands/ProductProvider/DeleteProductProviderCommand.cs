using Dms.Common.Abstractions.Mediator;

namespace Dms.Warehouse.Domain.Commands.ProductProvider
{
    public sealed record DeleteProductProviderCommand(Guid Id) : ICommand<bool>;
}
