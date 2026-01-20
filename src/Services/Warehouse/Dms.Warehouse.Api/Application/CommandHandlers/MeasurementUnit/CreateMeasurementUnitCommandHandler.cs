using AutoMapper;
using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Dms.Warehouse.Domain.Commands.MeasurementUnit;
using Dms.Warehouse.Infrastructure.Persistance;
using Microsoft.EntityFrameworkCore;

namespace Dms.Warehouse.API.Application.CommandHandlers.MeasurementUnit
{
    public sealed record CreateMeasurementUnitCommandHandler : ICommandHandler<CreateMeasurementUnitCommand, Guid>
    {
        private readonly IDbContext _context;
        private readonly IMapper _mapper;

        public CreateMeasurementUnitCommandHandler(IDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        public async Task<Guid> Handle(CreateMeasurementUnitCommand request, CancellationToken cancellationToken)
        {
            var measurementUnit = await _context.MeasurementUnits.FirstOrDefaultAsync(x => x.Name == request.Name);

            if (measurementUnit != null)
            {
                throw new DublicationException($"MeasurementUnit called {measurementUnit.Name}");
            }

            measurementUnit = _mapper.Map(request, measurementUnit);

            await _context.MeasurementUnits.AddAsync(measurementUnit, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return measurementUnit.Id;
        }
    }
}
