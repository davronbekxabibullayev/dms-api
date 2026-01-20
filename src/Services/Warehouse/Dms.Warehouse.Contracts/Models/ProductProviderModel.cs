namespace Dms.Warehouse.Contracts.Models
{
    public sealed record ProductProviderModel(Guid Id,
        string Name,
        string Code,
        string Details);
}
