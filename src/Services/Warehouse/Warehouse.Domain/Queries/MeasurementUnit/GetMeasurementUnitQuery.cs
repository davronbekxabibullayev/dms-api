using Dms.Common.Abstractions.Mediator;
using Dms.Warehouse.Contracts.Models;

namespace Dms.Warehouse.Domain.Queries.MeasurementUnit
{
    public sealed record GetMeasurementUnitQuery(Guid Id) : IQuery<MeasurementUnitModel>;
}
