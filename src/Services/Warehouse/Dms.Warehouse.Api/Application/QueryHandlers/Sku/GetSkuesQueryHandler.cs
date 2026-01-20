using AutoMapper;
using AutoMapper.QueryableExtensions;
using Dms.Common.Abstractions.Mediator;
using Dms.Warehouse.Contracts.Models;
using Dms.Warehouse.Domain.Queries.Sku;
using Dms.Warehouse.Infrastructure.Persistance;

namespace Dms.Warehouse.Api.Application.QueryHandlers.Sku
{
    public sealed record GetSkuesQueryHandler : IQueryHandler<GetSkuesQuery, IEnumerable<SkuModel>>
    {
        private readonly IDbContext _context;
        private readonly IMapper _mapper;

        public GetSkuesQueryHandler(IDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        public Task<IEnumerable<SkuModel>> Handle(GetSkuesQuery request, CancellationToken cancellationToken)
        {
            var skues = _context.Skues
                                .ProjectTo<SkuModel>(_mapper.ConfigurationProvider)
                                .AsEnumerable();

            return Task.FromResult(skues);
        }
    }
}
