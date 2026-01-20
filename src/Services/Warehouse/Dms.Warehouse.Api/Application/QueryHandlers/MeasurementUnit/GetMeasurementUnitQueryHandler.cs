using AutoMapper;
using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Dms.Warehouse.Contracts.Models;
using Dms.Warehouse.Domain.Queries.MeasurementUnit;
using Dms.Warehouse.Infrastructure.Persistance;
using Microsoft.EntityFrameworkCore;

namespace Dms.Warehouse.Api.Application.QueryHandlers.MeasurementUnit
{
    public sealed record GetMeasurementUnitQueryHandler : IQueryHandler<GetMeasurementUnitQuery, MeasurementUnitModel>
    {
        private readonly IDbContext _dbContext;
        private readonly IMapper _mapper;
        public GetMeasurementUnitQueryHandler(IDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }

        public async Task<MeasurementUnitModel> Handle(GetMeasurementUnitQuery request, CancellationToken cancellationToken)
        {
            var measurementUnit = await _dbContext.MeasurementUnits.FirstOrDefaultAsync(a => a.Id == request.Id, cancellationToken);

            if (measurementUnit == null)
            {
                throw new NotFoundException();
            }

            var measurementUnitModel = _mapper.Map<MeasurementUnitModel>(measurementUnit);

            return measurementUnitModel;
        }
    }
}
