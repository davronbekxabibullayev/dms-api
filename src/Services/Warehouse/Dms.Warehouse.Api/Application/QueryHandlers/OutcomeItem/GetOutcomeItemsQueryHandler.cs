using AutoMapper;
using AutoMapper.QueryableExtensions;
using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Dms.Warehouse.Contracts.Models;
using Dms.Warehouse.Domain.Queries.OutcomeItem;
using Dms.Warehouse.Infrastructure.Persistance;
using Microsoft.EntityFrameworkCore;

namespace Dms.Warehouse.Api.Application.QueryHandlers.OutcomeItem
{
    public sealed record GetOutcomeItemsQueryHandler : IQueryHandler<GetOutcomeItemsQuery, IEnumerable<OutcomeItemModel>>
    {
        private readonly IDbContext _dbContext;
        private readonly IMapper _mapper;
        public GetOutcomeItemsQueryHandler(IDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }
        public async Task<IEnumerable<OutcomeItemModel>> Handle(GetOutcomeItemsQuery request, CancellationToken cancellationToken)
        {
            var outcomeItems = await _dbContext.ProductOutcomeItems.ProjectTo<OutcomeItemModel>(_mapper.ConfigurationProvider).ToListAsync(cancellationToken);

            if (outcomeItems.Count == 0)
            {
                throw new NotFoundException();
            }

            return outcomeItems;
        }
    }
}
