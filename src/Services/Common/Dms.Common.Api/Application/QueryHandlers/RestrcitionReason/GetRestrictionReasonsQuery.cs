using AutoMapper;
using AutoMapper.QueryableExtensions;
using Dms.Common.Abstractions.Mediator;
using Dms.Common.Contracts.Models;
using Dms.Common.Domain.Queries.Country;
using Dms.Common.Domain.Queries.RestrictionReason;
using Dms.Common.Infrastructure.Persistance;

namespace Dms.Common.Api.Application.QueryHandlers.RestrcitionReason
{
    public sealed record GetRestrictionReasonsQueryHandler : IQueryHandler<GetRestrictionReasonsQuery, IEnumerable<RestrictionReasonModel>>
    {
        private readonly IDbContext _dbContext;
        private readonly IMapper _mapper;
        public GetRestrictionReasonsQueryHandler(IDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }
        public Task<IEnumerable<RestrictionReasonModel>> Handle(GetRestrictionReasonsQuery request, CancellationToken cancellationToken)
        {
            var entityList = _dbContext.RestrictionReasons.ProjectTo<RestrictionReasonModel>(_mapper.ConfigurationProvider).AsEnumerable();

            return Task.FromResult(entityList);
        }
    }
}
