using AutoMapper;
using Dms.Common.Abstractions.Mediator;
using Dms.Common.Contracts.Models;
using Dms.Common.Domain.Queries.RestrictionReason;
using Dms.Common.Extensions;
using Dms.Common.Infrastructure.Persistance;
using Dms.Common.Models;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace Dms.Common.Api.Application.QueryHandlers.RestrcitionReason
{
    public class GetRestrictionReasonsTableQueryHandler : IQueryHandler<GetRestrictionReasonsTableQuery, TableDataResult>
    {
        private readonly IDbContext _dbContext;
        private readonly IMapper _mapper;

        public GetRestrictionReasonsTableQueryHandler(IDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }
        public Task<TableDataResult> Handle(GetRestrictionReasonsTableQuery request, CancellationToken cancellationToken)
        {
            var queryResult = _dbContext.RestrictionReasons
                           .AsQueryable()
                           .OrderBy(c => c.Name)
                           .GetAsTable(request.Filter, out int total)
                           .AsEnumerable();

            var entities = _mapper.Map<IEnumerable<RestrictionReasonModel>>(queryResult);

            return Task.FromResult(new TableDataResult(entities, total));
        }
    }
}
