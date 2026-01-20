using AutoMapper;
using Dms.Common.Abstractions.Mediator;
using Dms.Common.Contracts.Models;
using Dms.Common.Domain.Queries.Price;
using Dms.Common.Infrastructure.Persistance;

namespace Dms.Common.Api.Application.QueryHandlers.Price
{
    public sealed class GetDentalServicePricesQueryHandler : IQueryHandler<GetDentalServicePricesQuery, IEnumerable<PriceModel>>
    {
        private readonly IDbContext _dbContext;
        private readonly IMapper _mapper;
        public GetDentalServicePricesQueryHandler(IDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }
        public Task<IEnumerable<PriceModel>> Handle(GetDentalServicePricesQuery request, CancellationToken cancellationToken)
        {
            var dentalServicePrices = _dbContext.Prices
                .Where(x => x.DentalServiceId == request.Id)
                .OrderByDescending(num => num)
                .AsEnumerable();

            var prices = _mapper.Map<IEnumerable<PriceModel>>(dentalServicePrices);

            return Task.FromResult(prices);
        }
    }
}
