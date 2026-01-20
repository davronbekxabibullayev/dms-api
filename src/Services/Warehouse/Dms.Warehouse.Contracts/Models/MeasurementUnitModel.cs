using Dms.Common.Enums;

namespace Dms.Warehouse.Contracts.Models
{
    public sealed record MeasurementUnitModel(Guid Id,
        string ShortName,
        MeasurementType Type,
        double Multiplier);
}
