using AutoMapper;
using AutoMapper.QueryableExtensions;
using Dms.Common.Abstractions.Mediator;
using Dms.Common.Contracts.Models;
using Dms.Common.Domain.Queries.City;
using Dms.Common.Infrastructure.Persistance;

namespace Dms.Common.Api.Application.QueryHandlers.City
{
    public sealed record GetCitiesQueryHandler : IQueryHandler<GetCitiesQuery, IEnumerable<CityModel>>
    {
        private readonly IDbContext _dbContext;
        private readonly IMapper _mapper;

        public GetCitiesQueryHandler(IDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }

        public Task<IEnumerable<CityModel>> Handle(GetCitiesQuery query, CancellationToken cancellationToken)
        {
            var cities = _dbContext.Cities.ProjectTo<CityModel>(_mapper.ConfigurationProvider).AsEnumerable();

            return Task.FromResult(cities);
        }
    }
}
