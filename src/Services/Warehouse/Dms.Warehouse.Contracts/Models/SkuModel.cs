namespace Dms.Warehouse.Contracts.Models
{
    public sealed record SkuModel(Guid Id,
        Guid ProductId,
        double Price,
        double Amount,
        string Number,
        Guid MeasureentUnitId);
}