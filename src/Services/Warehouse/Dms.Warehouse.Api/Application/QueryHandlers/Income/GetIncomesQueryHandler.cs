using AutoMapper;
using AutoMapper.QueryableExtensions;
using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Dms.Warehouse.Contracts.Models;
using Dms.Warehouse.Domain.Queries.Income;
using Dms.Warehouse.Infrastructure.Persistance;
using Microsoft.EntityFrameworkCore;

namespace Dms.Warehouse.Api.Application.QueryHandlers.Income
{
    public sealed record GetIncomesQueryHandler : IQueryHandler<GetIncomesQuery, IEnumerable<IncomeModel>>
    {
        private readonly IDbContext _dbContext;
        private readonly IMapper _mapper;

        public GetIncomesQueryHandler(IDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }

        public async Task<IEnumerable<IncomeModel>> Handle(GetIncomesQuery request, CancellationToken cancellationToken)
        {
            var products = await _dbContext.Products.ProjectTo<IncomeModel>(_mapper.ConfigurationProvider).ToListAsync(cancellationToken);

            if (products.Count == 0)
            {
                throw new NotFoundException();
            }

            return products;
        }
    }
}
