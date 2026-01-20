using AutoMapper;
using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Dms.Warehouse.Contracts.Models;
using Dms.Warehouse.Domain.Queries.Product;
using Dms.Warehouse.Infrastructure.Persistance;

namespace Dms.Warehouse.Api.Application.QueryHandlers.Product
{
    public sealed record GetProductQueryHandler : IQueryHandler<GetProductQuery, WareHouseModel>
    {
        private readonly IDbContext _dbContext;
        private readonly IMapper _mapper;
        public GetProductQueryHandler(IDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }
        public async Task<WareHouseModel> Handle(GetProductQuery request, CancellationToken cancellationToken)
        {
            var product = await _dbContext.Products.FindAsync(request.Id, cancellationToken);

            if (product == null)
            {
                throw new NotFoundException();
            }

            var productModel = _mapper.Map<WareHouseModel>(product);

            return productModel;

        }
    }
}
