using AutoMapper;
using Dms.Common.Abstractions.Mediator;
using Dms.Common.Contracts.Models;
using Dms.Common.Domain.Queries.Country;
using Dms.Common.Extensions;
using Dms.Common.Infrastructure.Persistance;
using Dms.Common.Models;

namespace Dms.Common.Api.Application.QueryHandlers.Country
{
    public class GetCountriesTableQueryHandler : IQueryHandler<GetCountriesTableQuery, TableDataResult>
    {
        private readonly IDbContext _dbContext;
        private readonly IMapper _mapper;
        public GetCountriesTableQueryHandler(IDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }
        public Task<TableDataResult> Handle(GetCountriesTableQuery request, CancellationToken cancellationToken)
        {
            var queryResult = _dbContext.Countries
                .AsQueryable()
                .OrderBy(c => c.Name)
                .GetAsTable(request.Filter, out int total)
                .AsEnumerable();

            var countries = _mapper.Map<IEnumerable<CountryModel>>(queryResult);

            return Task.FromResult(new TableDataResult(countries, total));
        }
    }
}
