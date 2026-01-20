using AutoMapper;
using Dms.Common.Abstractions.Mediator;
using Dms.Common.Contracts.Models;
using Dms.Common.Domain.Queries.City;
using Dms.Common.Extensions;
using Dms.Common.Infrastructure.Persistance;
using Dms.Common.Models;

namespace Dms.Common.Api.Application.QueryHandlers.City
{
    public class GetCitiesTableQueryHandler : IQueryHandler<GetCitiesTableQuery, TableDataResult>
    {
        private readonly IDbContext _dbContext;
        private readonly IMapper _mapper;
        public GetCitiesTableQueryHandler(IDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }
        public Task<TableDataResult> Handle(GetCitiesTableQuery request, CancellationToken cancellationToken)
        {
            var queryResult = _dbContext.Cities
                .AsQueryable()
                .OrderBy(c => c.Name)
                .GetAsTable(request.Filter, out int total)
                .AsEnumerable();

            var cities = _mapper.Map<IEnumerable<CityModel>>(queryResult);

            return Task.FromResult(new TableDataResult(cities, total));
        }
    }
}
