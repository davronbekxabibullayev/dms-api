using AutoMapper;
using AutoMapper.QueryableExtensions;
using Dms.Common.Abstractions.Mediator;
using Dms.Warehouse.Contracts.Models;
using Dms.Warehouse.Domain.Queries.Product;
using Dms.Warehouse.Infrastructure.Persistance;

namespace Dms.Warehouse.Api.Application.QueryHandlers.Product
{
    public sealed record GetProductsQueryHandler : IQueryHandler<GetProductsQuery, IEnumerable<WareHouseModel>>
    {
        private readonly IDbContext _dbContext;
        private readonly IMapper _mapper;
        public GetProductsQueryHandler(IDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }
        public Task<IEnumerable<WareHouseModel>> Handle(GetProductsQuery request, CancellationToken cancellationToken)
        {
            var products = _dbContext.Products
                                     .ProjectTo<WareHouseModel>(_mapper.ConfigurationProvider)
                                     .AsEnumerable();

            return Task.FromResult(products);
        }
    }
}
