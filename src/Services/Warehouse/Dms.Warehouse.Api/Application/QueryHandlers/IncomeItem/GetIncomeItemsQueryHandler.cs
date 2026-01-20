using AutoMapper;
using AutoMapper.QueryableExtensions;
using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Dms.Warehouse.Contracts.Models;
using Dms.Warehouse.Domain.Queries.IncomeItem;
using Dms.Warehouse.Infrastructure.Persistance;
using Microsoft.EntityFrameworkCore;

namespace Dms.Warehouse.Api.Application.QueryHandlers.IncomeItem
{
    public sealed record GetIncomeItemsQueryHandler : IQueryHandler<GetIncomeItemsQuery, IEnumerable<IncomeItemModel>>
    {
        private readonly IDbContext _dbContext;
        private readonly IMapper _mapper;
        public GetIncomeItemsQueryHandler(IDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }
        public async Task<IEnumerable<IncomeItemModel>> Handle(GetIncomeItemsQuery request, CancellationToken cancellationToken)
        {
            var productIncomeItemModels = await _dbContext.ProductIncomeItems.ProjectTo<IncomeItemModel>(_mapper.ConfigurationProvider).ToListAsync(cancellationToken);

            if (productIncomeItemModels.Count == 0)
            {
                throw new NotFoundException();
            }

            return productIncomeItemModels;
        }
    }
}
