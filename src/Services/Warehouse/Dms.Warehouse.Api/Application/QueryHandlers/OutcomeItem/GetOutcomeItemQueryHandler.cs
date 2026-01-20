using AutoMapper;
using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Dms.Warehouse.Contracts.Models;
using Dms.Warehouse.Domain.Queries.OutcomeItem;
using Dms.Warehouse.Infrastructure.Persistance;

namespace Dms.Warehouse.Api.Application.QueryHandlers.OutcomeItem
{
    public sealed record GetOutcomeItemQueryHandler : IQueryHandler<GetOutcomeItemQuery, OutcomeItemModel>
    {
        private readonly IDbContext _dbContext;
        private readonly IMapper _mapper;
        public GetOutcomeItemQueryHandler(IDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }
        public async Task<OutcomeItemModel> Handle(GetOutcomeItemQuery request, CancellationToken cancellationToken)
        {
            var outcomeItem = _dbContext.ProductOutcomeItems.FindAsync(request.Id, cancellationToken);

            if (outcomeItem == null)
            {
                throw new NotFoundException();
            }

            var outcomeItemModel = _mapper.Map<OutcomeItemModel>(outcomeItem);

            return outcomeItemModel;
        }
    }
}
