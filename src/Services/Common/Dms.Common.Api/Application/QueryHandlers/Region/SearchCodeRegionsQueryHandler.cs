using AutoMapper;
using AutoMapper.QueryableExtensions;
using Dms.Common.Abstractions.Mediator;
using Dms.Common.Contracts.Models;
using Dms.Common.Domain.Queries.Region;
using Dms.Common.Infrastructure.Persistance;
using Microsoft.EntityFrameworkCore;

namespace Dms.Common.Api.Application.QueryHandlers.Region
{
    public sealed record SearchCodeRegionsQueryHandler : IQueryHandler<SearchCodeRegionsQuery, IEnumerable<RegionModel>>
    {
        private readonly IDbContext _dbContext;
        private readonly IMapper _mapper;

        public SearchCodeRegionsQueryHandler(IDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }

        public async Task<IEnumerable<RegionModel>> Handle(SearchCodeRegionsQuery request, CancellationToken cancellationToken)
        {
            return await _dbContext.Regions
                .Where(x => request.Codes.Contains(x.Code))
                        .ProjectTo<RegionModel>(_mapper.ConfigurationProvider)
                .ToListAsync(cancellationToken);
        }
    }
}
