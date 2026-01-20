namespace Dms.Warehouse.Contracts.Models
{
    public record WareHouseModel(Guid Id,
        string Name,
        string NameUz,
        string NameKa,
        string NameRu,
        string Barcode,
        Guid MeasurementUnitId);
}
