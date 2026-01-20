using Dms.Common.Abstractions.Mediator;

namespace Dms.Warehouse.Domain.Commands.Warehouse
{
    public sealed record UpdateWareHouseCommand(Guid Id,
        string Name,
        string NameUz,
        string NameRu,
        string NameKa,
        string Code) : ICommand<Guid>;
}
