using AutoMapper;
using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Dms.Warehouse.Domain.Commands.MeasurementUnit;
using Dms.Warehouse.Infrastructure.Persistance;
using Microsoft.EntityFrameworkCore;

namespace Dms.Warehouse.Api.Application.CommandHandlers.MeasurementUnit
{
    public class UpdateMeasurementUnitCommandHandler : ICommandHandler<UpdateMeasurementUnitCommand, Guid>
    {
        private readonly IDbContext _context;
        private readonly IMapper _mapper;

        public UpdateMeasurementUnitCommandHandler(IDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        public async Task<Guid> Handle(UpdateMeasurementUnitCommand request, CancellationToken cancellationToken)
        {
            var measurementUnit = await _context.MeasurementUnits
                                                .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

            if (measurementUnit == null)
            {
                throw new NotFoundException("MeasurementUnit is not found!");
            }

            if (await _context.MeasurementUnits.AnyAsync(x => x.Name == request.Name && x.Id != request.Id, cancellationToken))
            {
                throw new DublicationException("MeasurementUnit");
            }

            measurementUnit = _mapper.Map(request, measurementUnit);

            _context.MeasurementUnits.Update(measurementUnit);
            await _context.SaveChangesAsync(cancellationToken);

            return measurementUnit.Id;
        }
    }
}
