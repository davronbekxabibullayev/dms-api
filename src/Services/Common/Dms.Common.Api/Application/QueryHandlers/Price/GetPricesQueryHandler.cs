using AutoMapper;
using AutoMapper.QueryableExtensions;
using Dms.Common.Abstractions.Mediator;
using Dms.Common.Contracts.Models;
using Dms.Common.Domain.Queries.Price;
using Dms.Common.Infrastructure.Persistance;

namespace Dms.Common.Api.Application.QueryHandlers.Price
{
    public sealed record GetPricesQueryHandler : IQueryHandler<GetPricesQuery, IEnumerable<PriceModel>>
    {
        private readonly IDbContext _dbContext;
        private readonly IMapper _mapper;

        public GetPricesQueryHandler(IDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }

        public Task<IEnumerable<PriceModel>> Handle(GetPricesQuery request, CancellationToken cancellationToken)
        {
            var PriceList = _dbContext.Prices.ProjectTo<PriceModel>(_mapper.ConfigurationProvider).AsEnumerable();

            return Task.FromResult(PriceList);
        }
    }
}
