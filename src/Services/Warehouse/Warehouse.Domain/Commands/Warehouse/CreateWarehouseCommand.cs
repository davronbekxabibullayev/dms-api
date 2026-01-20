using Dms.Common.Abstractions.Mediator;

namespace Dms.Warehouse.Domain.Commands.Warehouse
{
    public sealed record CreateWarehouseCommand(string Name,
        string NameUz,
        string NameRu,
        string NameKa,
        string Code) : ICommand<Guid>;
}
