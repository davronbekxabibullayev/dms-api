using AutoMapper;
using AutoMapper.QueryableExtensions;
using Dms.Common.Abstractions.Mediator;
using Dms.Warehouse.Contracts.Models;
using Dms.Warehouse.Domain.Queries.MeasurementUnit;
using Dms.Warehouse.Infrastructure.Persistance;

namespace Dms.Warehouse.Api.Application.QueryHandlers.MeasurementUnit
{
    public sealed record GetMeasurementUnitsQueryHandler : IQueryHandler<GetMeasurementUnitsQuery, IEnumerable<MeasurementUnitModel>>
    {
        private readonly IDbContext _dbContext;
        private readonly IMapper _mapper;

        public GetMeasurementUnitsQueryHandler(IDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }

        public Task<IEnumerable<MeasurementUnitModel>> Handle(GetMeasurementUnitsQuery request, CancellationToken cancellationToken)
        {
            var MeasurementUnits = _dbContext.MeasurementUnits
                                             .ProjectTo<MeasurementUnitModel>(_mapper.ConfigurationProvider)
                                             .AsEnumerable();

            return Task.FromResult(MeasurementUnits);
        }
    }
}
