using AutoMapper;
using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Dms.Warehouse.Contracts.Models;
using Dms.Warehouse.Domain.Queries.ProductProvider;
using Dms.Warehouse.Infrastructure.Persistance;

namespace Dms.Warehouse.Api.Application.QueryHandlers.ProductProvider
{
    public sealed record GetProductProviderQueryHandler : IQueryHandler<GetProductProviderQuery, ProductProviderModel>
    {
        private readonly IDbContext _dbContext;
        private readonly IMapper _mapper;
        public GetProductProviderQueryHandler(IDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }
        public async Task<ProductProviderModel> Handle(GetProductProviderQuery request, CancellationToken cancellationToken)
        {
            var productProvider = _dbContext.ProductProviders.FindAsync(request.Id, cancellationToken);

            if (productProvider == null)
            {
                throw new NotFoundException("ProductProvider is not found!");
            }

            var productProviderModel = _mapper.Map<ProductProviderModel>(productProvider);

            return productProviderModel;
        }
    }
}
