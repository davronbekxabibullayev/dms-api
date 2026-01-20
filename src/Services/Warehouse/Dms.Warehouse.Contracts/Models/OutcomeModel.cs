using Dms.Common.Enums;

namespace Dms.Warehouse.Contracts.Models
{
    public record OutcomeModel(Guid Id,
        DateTimeOffset Date,
        OutcomeStatus Status);
}
