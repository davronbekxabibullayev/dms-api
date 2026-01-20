using AutoMapper;
using AutoMapper.QueryableExtensions;
using Dms.Common.Abstractions.Mediator;
using Dms.Common.Contracts.Models;

using Dms.Common.Domain.Queries.ServiceGroup;
using Dms.Common.Infrastructure.Persistance;
using Microsoft.EntityFrameworkCore;

namespace Dms.Common.Api.Application.QueryHandlers.ServiceGroup
{
    public sealed record GetServiceGroupsQueryHandler : IQueryHandler<GetServiceGroupsQuery, IEnumerable<ServiceGroupModel>>
    {
        private readonly IDbContext _dbContext;
        private readonly IMapper _mapper;

        public GetServiceGroupsQueryHandler(IDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }

        public Task<IEnumerable<ServiceGroupModel>> Handle(GetServiceGroupsQuery request, CancellationToken cancellationToken)
        {
            var serviceGroupList = _dbContext.ServiceGroups
                .Include("DentalServiceGroups.DentalService")
                .ProjectTo<ServiceGroupModel>(_mapper.ConfigurationProvider).AsEnumerable();

            return Task.FromResult(serviceGroupList);
        }
    }
}
