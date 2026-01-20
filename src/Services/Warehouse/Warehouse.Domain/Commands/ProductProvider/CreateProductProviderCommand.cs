using Dms.Common.Abstractions.Mediator;

namespace Dms.Warehouse.Domain.Commands.ProductProvider
{
    public sealed record CreateProductProviderCommand(string Name,
        string Code,
        string Details) : ICommand<Guid>;
}
