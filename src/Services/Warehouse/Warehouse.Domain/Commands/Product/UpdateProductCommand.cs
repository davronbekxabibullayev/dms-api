using Dms.Common.Abstractions.Mediator;

namespace Dms.Warehouse.Domain.Commands.Product
{
    public sealed record UpdateProductCommand(Guid Id,
        string Name,
        string NameUz,
        string NameRu,
        string NameKa,
        Guid MeasurementUnitId,
        string Barcode) : ICommand<Guid>;
}
