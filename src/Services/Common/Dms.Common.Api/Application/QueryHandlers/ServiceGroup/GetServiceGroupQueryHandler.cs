using AutoMapper;
using Dms.Common.Abstractions.Mediator;
using Dms.Common.Contracts.Models;
using Dms.Common.Domain.Queries.ServiceGroup;
using Dms.Common.Infrastructure.Persistance;
using Dms.Core.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Dms.Common.Api.Application.QueryHandlers.ServiceGroup
{
    public sealed record GetServiceGroupQueryHandler : IQueryHandler<GetServiceGroupQuery, ServiceGroupModel>
    {
        private readonly IDbContext _dbContext;
        private readonly IMapper _mapper;

        public GetServiceGroupQueryHandler(IDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }

        public async Task<ServiceGroupModel> Handle(GetServiceGroupQuery request, CancellationToken cancellationToken)
        {
            var serviceGroup = await _dbContext.ServiceGroups
                .Include("DentalServiceGroups.DentalService")
                .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken) ?? throw new NotFoundException();

            return _mapper.Map<ServiceGroupModel>(serviceGroup);
        }
    }
}
