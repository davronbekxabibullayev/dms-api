using AutoMapper;
using AutoMapper.QueryableExtensions;
using Dms.Common.Abstractions.Mediator;
using Dms.Common.Contracts.Models;
using Dms.Common.Domain.Queries.Region;
using Dms.Common.Infrastructure.Persistance;

namespace Dms.Common.Api.Application.QueryHandlers.Region
{
    public sealed record GetRegionsQueryHandler : IQueryHandler<GetRegionsQuery, IEnumerable<RegionModel>>
    {
        private readonly IDbContext _dbContext;
        private readonly IMapper _mapper;

        public GetRegionsQueryHandler(IDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }

        public Task<IEnumerable<RegionModel>> Handle(GetRegionsQuery request, CancellationToken cancellationToken)
        {
            var regionList = _dbContext.Regions.ProjectTo<RegionModel>(_mapper.ConfigurationProvider).AsEnumerable();

            return Task.FromResult(regionList);
        }
    }
}
