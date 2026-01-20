using AutoMapper;
using AutoMapper.QueryableExtensions;
using Dms.Common.Abstractions.Mediator;
using Dms.Warehouse.Contracts.Models;
using Dms.Warehouse.Domain.Queries.Outcome;
using Dms.Warehouse.Infrastructure.Persistance;

namespace Dms.Warehouse.Api.Application.QueryHandlers.Outcome
{
    public sealed record GetOutcomesQueryHandler : IQueryHandler<GetOutcomesQuery, IEnumerable<OutcomeModel>>
    {
        private readonly IDbContext _dbContext;
        private readonly IMapper _mapper;
        public GetOutcomesQueryHandler(IDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }
        public Task<IEnumerable<OutcomeModel>> Handle(GetOutcomesQuery request, CancellationToken cancellationToken)
        {
            var outcomeModels = _dbContext.ProductOutcomes.ProjectTo<OutcomeModel>(_mapper.ConfigurationProvider).AsEnumerable();

            return Task.FromResult(outcomeModels);
        }
    }
}
