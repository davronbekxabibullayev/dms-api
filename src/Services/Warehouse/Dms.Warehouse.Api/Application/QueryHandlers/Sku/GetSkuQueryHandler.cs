using AutoMapper;
using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Dms.Warehouse.Contracts.Models;
using Dms.Warehouse.Domain.Queries.Sku;
using Dms.Warehouse.Infrastructure.Persistance;
using Microsoft.EntityFrameworkCore;

namespace Dms.Warehouse.Api.Application.QueryHandlers.Sku
{
    public sealed record GetSkuQueryHandler : IQueryHandler<GetSkuQuery, SkuModel>
    {
        private readonly IDbContext _context;
        private readonly IMapper _mapper;

        public GetSkuQueryHandler(IDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<SkuModel> Handle(GetSkuQuery request, CancellationToken cancellationToken)
        {
            var sku = await _context.Skues
                                    .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

            if (sku == null)
            {
                throw new NotFoundException("Sku is not found!");
            }

            var model = _mapper.Map<SkuModel>(sku);

            return model;
        }
    }
}
