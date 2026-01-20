using Dms.Common.Enums;

namespace Dms.Warehouse.Contracts.Models
{
    public record IncomeModel(Guid Id,
        DateTimeOffset Date,
        IncomeStatus Status);
}
