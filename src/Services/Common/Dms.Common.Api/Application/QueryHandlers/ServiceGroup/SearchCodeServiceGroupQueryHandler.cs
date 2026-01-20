using AutoMapper;
using Dms.Common.Abstractions.Mediator;
using Dms.Common.Contracts.Models;
using Dms.Common.Domain.Queries.ServiceGroup;
using Dms.Common.Infrastructure.Persistance;
using Dms.Core.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Dms.Common.Api.Application.QueryHandlers.ServiceGroup
{
    public sealed record SearchCodeServiceGroupQueryHandler : IQueryHandler<SearchCodeServiceGroupQuery, ServiceGroupModel>
    {
        private readonly IDbContext _dbContext;
        private readonly IMapper _mapper;

        public SearchCodeServiceGroupQueryHandler(IDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }
        public async Task<ServiceGroupModel> Handle(SearchCodeServiceGroupQuery request, CancellationToken cancellationToken)
        {
            var serviceGroup = await _dbContext.ServiceGroups.FirstOrDefaultAsync(x => x.Code == request.Code, cancellationToken) ?? throw new NotFoundException();

            return _mapper.Map<ServiceGroupModel>(serviceGroup);
        }
    }
}
