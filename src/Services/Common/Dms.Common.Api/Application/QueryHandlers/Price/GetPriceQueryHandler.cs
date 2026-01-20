using AutoMapper;
using Dms.Common.Abstractions.Mediator;
using Dms.Common.Contracts.Models;
using Dms.Common.Domain.Queries.Price;
using Dms.Common.Infrastructure.Persistance;
using Dms.Core.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Dms.Common.Api.Application.QueryHandlers.Price
{
    public sealed record GetPriceQueryHandler : IQueryHandler<GetPriceQuery, PriceModel>
    {
        private readonly IDbContext _dbContext;
        private readonly IMapper _mapper;

        public GetPriceQueryHandler(IDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }

        public async Task<PriceModel> Handle(GetPriceQuery request, CancellationToken cancellationToken)
        {
            var Price = await _dbContext.Prices.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken) ?? throw new NotFoundException();

            return _mapper.Map<PriceModel>(Price);
        }
    }
}
