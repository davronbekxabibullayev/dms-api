using AutoMapper;
using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Dms.Warehouse.Contracts.Models;
using Dms.Warehouse.Domain.Queries.Outcome;
using Dms.Warehouse.Infrastructure.Persistance;

namespace Dms.Warehouse.Api.Application.QueryHandlers.Outcome
{
    public sealed record GetOutcomeQueryHandler : IQueryHandler<GetOutcomeQuery, OutcomeModel>
    {
        private readonly IDbContext _dbContext;
        private readonly IMapper _mapper;
        public GetOutcomeQueryHandler(IDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }
        public async Task<OutcomeModel> Handle(GetOutcomeQuery request, CancellationToken cancellationToken)
        {
            var outcome = await _dbContext.ProductOutcomes.FindAsync(request.Id, cancellationToken);

            if (outcome == null)
            {
                throw new NotFoundException();
            }

            var outcomeModel = _mapper.Map<OutcomeModel>(outcome);

            return outcomeModel;
        }
    }
}
