using AutoMapper;
using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Dms.Warehouse.Contracts.Models;
using Dms.Warehouse.Domain.Queries.IncomeItem;
using Dms.Warehouse.Infrastructure.Persistance;

namespace Dms.Warehouse.Api.Application.QueryHandlers.IncomeItem
{
    public sealed record GetIncomeItemQueryHandler : IQueryHandler<GetIncomeItemQuery, IncomeItemModel>
    {
        private readonly IDbContext _dbContext;
        private readonly IMapper _mapper;
        public GetIncomeItemQueryHandler(IDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }
        public async Task<IncomeItemModel> Handle(GetIncomeItemQuery request, CancellationToken cancellationToken)
        {
            var incomeItem = _dbContext.ProductIncomeItems.FindAsync(request.Id, cancellationToken);

            if (incomeItem == null)
            {
                throw new NotFoundException();
            }

            var incomeItemModel = _mapper.Map<IncomeItemModel>(incomeItem);

            return incomeItemModel;
        }

    }
}
