namespace Dms.Warehouse.Contracts.Models
{
    public sealed record WarehouseModel(Guid Id,
        string Name,
        string NameUz,
        string NameKa,
        string NameRu,
        string Code);
}
