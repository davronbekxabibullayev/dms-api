using Dms.Common.Abstractions.Mediator;

namespace Dms.Warehouse.Domain.Commands.Product
{
    public sealed record CreateProductCommand(string Name,
        string NameUz,
        string NameRu,
        string NameKa,
        string Code) : ICommand<Guid>;
}