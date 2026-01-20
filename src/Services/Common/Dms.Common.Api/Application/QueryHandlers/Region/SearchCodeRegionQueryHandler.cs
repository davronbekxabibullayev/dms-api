using AutoMapper;
using Dms.Common.Abstractions.Mediator;
using Dms.Common.Contracts.Models;
using Dms.Common.Domain.Queries.Region;
using Dms.Common.Infrastructure.Persistance;
using Dms.Core.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Dms.Common.Api.Application.QueryHandlers.Region
{
    public sealed record SearchCodeRegionQueryHandler : IQueryHandler<SearchCodeRegionQuery, RegionModel>
    {
        private readonly IDbContext _dbContext;
        private readonly IMapper _mapper;

        public SearchCodeRegionQueryHandler(IDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }
        public async Task<RegionModel> Handle(SearchCodeRegionQuery request, CancellationToken cancellationToken)
        {
            var region = await _dbContext.Regions.FirstOrDefaultAsync(x => x.Code == request.Code, cancellationToken) ?? throw new NotFoundException();

            return _mapper.Map<RegionModel>(region);
        }
    }
}
