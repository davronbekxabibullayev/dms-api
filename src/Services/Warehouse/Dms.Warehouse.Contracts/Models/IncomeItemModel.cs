namespace Dms.Warehouse.Contracts.Models
{
    public record IncomeItemModel(Guid Id,
        double Price,
        double Amount,
        double Markup);
}
