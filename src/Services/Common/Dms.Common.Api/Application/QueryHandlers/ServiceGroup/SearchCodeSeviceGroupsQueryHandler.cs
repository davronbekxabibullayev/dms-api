using AutoMapper;
using AutoMapper.QueryableExtensions;
using Dms.Common.Abstractions.Mediator;
using Dms.Common.Contracts.Models;
using Dms.Common.Domain.Queries.ServiceGroup;
using Dms.Common.Infrastructure.Persistance;
using Microsoft.EntityFrameworkCore;

namespace Dms.Common.Api.Application.QueryHandlers.ServiceGroup
{
    public sealed record SearchCodeServiceGroupsQueryHandler : IQueryHandler<SearchCodeServiceGroupsQuery, IEnumerable<ServiceGroupModel>>
    {
        private readonly IDbContext _dbContext;
        private readonly IMapper _mapper;

        public SearchCodeServiceGroupsQueryHandler(IDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ServiceGroupModel>> Handle(SearchCodeServiceGroupsQuery request, CancellationToken cancellationToken)
        {
            return await _dbContext.ServiceGroups
                .Where(x => request.Codes.Contains(x.Code))
                        .ProjectTo<ServiceGroupModel>(_mapper.ConfigurationProvider)
                .ToListAsync(cancellationToken);
        }
    }
}
