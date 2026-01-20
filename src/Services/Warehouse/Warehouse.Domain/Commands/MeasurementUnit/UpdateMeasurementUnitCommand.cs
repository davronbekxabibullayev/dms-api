using Dms.Common.Abstractions.Mediator;
using Dms.Common.Enums;

namespace Dms.Warehouse.Domain.Commands.MeasurementUnit
{
    public sealed record UpdateMeasurementUnitCommand(Guid Id,
        string Name,
        string NameUz,
        string NameRu,
        string NameKa,
        string ShortName,
        MeasurementType Type,
        double Multiplier) : ICommand<Guid>;
}
