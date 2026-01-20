using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Dms.Warehouse.Domain.Commands.MeasurementUnit;
using Dms.Warehouse.Infrastructure.Persistance;
using Microsoft.EntityFrameworkCore;

namespace Dms.Warehouse.Api.Application.CommandHandlers.MeasurementUnit
{
    public class DeleteMeasurementUnitCommandHandler : ICommandHandler<DeleteMeasurementUnitCommand, bool>
    {
        private readonly IDbContext _context;

        public DeleteMeasurementUnitCommandHandler(IDbContext context)
        {
            _context = context;
        }
        public async Task<bool> Handle(DeleteMeasurementUnitCommand request, CancellationToken cancellationToken)
        {
            var measurementUnit = await _context.MeasurementUnits
                                                .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

            if (measurementUnit == null)
            {
                throw new NotFoundException("MeasurementUnit is not found!");
            }

            _context.MeasurementUnits.Remove(measurementUnit);
            var result = await _context.SaveChangesAsync(cancellationToken);

            return result > 0;
        }
    }
}
