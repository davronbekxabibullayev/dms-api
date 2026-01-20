using AutoMapper;
using AutoMapper.QueryableExtensions;
using Dms.Common.Abstractions.Mediator;
using Dms.Warehouse.Contracts.Models;
using Dms.Warehouse.Domain.Queries.ProductProvider;
using Dms.Warehouse.Infrastructure.Persistance;

namespace Dms.Warehouse.Api.Application.QueryHandlers.ProductProvider
{
    public sealed record GetProductProvidersQueryHandler : IQueryHandler<GetProductProvidersQuery, IEnumerable<ProductProviderModel>>
    {
        private readonly IDbContext _dbContext;
        private readonly IMapper _mapper;
        public GetProductProvidersQueryHandler(IDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }
        public Task<IEnumerable<ProductProviderModel>> Handle(GetProductProvidersQuery request, CancellationToken cancellationToken)
        {
            var productProviders = _dbContext.ProductProviders
                                            .ProjectTo<ProductProviderModel>(_mapper.ConfigurationProvider)
                                            .AsEnumerable();

            return Task.FromResult(productProviders);
        }
    }
}
