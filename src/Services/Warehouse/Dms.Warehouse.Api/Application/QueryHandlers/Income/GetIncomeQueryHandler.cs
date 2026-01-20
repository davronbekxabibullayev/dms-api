using AutoMapper;
using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Dms.Warehouse.Contracts.Models;
using Dms.Warehouse.Domain.Queries.Income;
using Dms.Warehouse.Infrastructure.Persistance;

namespace Dms.Warehouse.Api.Application.QueryHandlers.Income
{
    public sealed record GetIncomeQueryHandler : IQueryHandler<GetIncomeQuery, IncomeModel>
    {
        private readonly IDbContext _dbContext;
        private readonly IMapper _mapper;
        public GetIncomeQueryHandler(IDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }
        public async Task<IncomeModel> Handle(GetIncomeQuery request, CancellationToken cancellationToken)
        {
            var income = await _dbContext.ProductIncomes.FindAsync(request.Id, cancellationToken);

            if (income == null)
            {
                throw new NotFoundException();
            }

            var incomeModel = _mapper.Map<IncomeModel>(income);

            return incomeModel;
        }
    }
}
