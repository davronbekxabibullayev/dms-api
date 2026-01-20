using Dms.Common.Abstractions.Mediator;

namespace Dms.Warehouse.Domain.Commands.MeasurementUnit
{
    public sealed record DeleteMeasurementUnitCommand(Guid Id) : ICommand<bool>;
}
