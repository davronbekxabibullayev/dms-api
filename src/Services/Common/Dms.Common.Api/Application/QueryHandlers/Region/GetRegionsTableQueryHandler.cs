using AutoMapper;
using Dms.Common.Abstractions.Mediator;
using Dms.Common.Contracts.Models;
using Dms.Common.Domain.Queries.Region;
using Dms.Common.Extensions;
using Dms.Common.Infrastructure.Persistance;
using Dms.Common.Models;
using Microsoft.EntityFrameworkCore;

namespace Dms.Common.Api.Application.QueryHandlers.Region
{
    public class GetRegionsTableQueryHandler : IQueryHandler<GetRegionsTableQuery, TableDataResult>
    {
        private readonly IDbContext _dbContext;
        private readonly IMapper _mapper;
        public GetRegionsTableQueryHandler(IDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }
        public Task<TableDataResult> Handle(GetRegionsTableQuery request, CancellationToken cancellationToken)
        {
            var queryResult = _dbContext.Regions
                .AsQueryable()
                .Include(i => i.Country)
                .OrderBy(c => c.Name)
                .GetAsTable(request.Filter, out int total)
                .AsEnumerable();

            var regions = _mapper.Map<IEnumerable<RegionModel>>(queryResult);

            return Task.FromResult(new TableDataResult(regions, total));
        }
    }
}
