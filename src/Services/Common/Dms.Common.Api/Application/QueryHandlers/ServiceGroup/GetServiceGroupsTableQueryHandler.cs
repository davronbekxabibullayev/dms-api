using AutoMapper;
using Dms.Common.Abstractions.Mediator;
using Dms.Common.Contracts.Models;
using Dms.Common.Domain.Queries.ServiceGroup;
using Dms.Common.Extensions;
using Dms.Common.Infrastructure.Persistance;
using Dms.Common.Models;
using Microsoft.EntityFrameworkCore;

namespace Dms.Common.Api.Application.QueryHandlers.ServiceGroup
{
    public class GetServiceGroupsTableQueryHandler : IQueryHandler<GetServiceGroupsTableQuery, TableDataResult>
    {
        private readonly IDbContext _dbContext;
        private readonly IMapper _mapper;
        public GetServiceGroupsTableQueryHandler(IDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }
        public Task<TableDataResult> Handle(GetServiceGroupsTableQuery request, CancellationToken cancellationToken)
        {
            var queryResult = _dbContext.ServiceGroups
                .AsQueryable()
                .Include(x => x.DentalServiceGroups)
                    .ThenInclude(th => th.DentalService)
                .OrderBy(c => c.Name)
                .GetAsTable(request.Filter, out int total)
                .AsEnumerable();

            var serviceGroups = _mapper.Map<IEnumerable<ServiceGroupModel>>(queryResult);

            return Task.FromResult(new TableDataResult(serviceGroups, total));
        }
    }
}
