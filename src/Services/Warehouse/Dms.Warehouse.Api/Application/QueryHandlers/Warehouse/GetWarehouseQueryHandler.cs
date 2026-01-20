using AutoMapper;
using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Dms.Warehouse.Contracts.Models;
using Dms.Warehouse.Domain.Queries.Warehouse;
using Dms.Warehouse.Infrastructure.Persistance;
using Microsoft.EntityFrameworkCore;

namespace Dms.Warehouse.Api.Application.QueryHandlers.Warehouse
{
    public sealed record GetWarehouseQueryHandler : IQueryHandler<GetWarehouseQuery, WarehouseModel>
    {
        private readonly IDbContext _context;
        private readonly IMapper _mapper;

        public GetWarehouseQueryHandler(IDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        public async Task<WarehouseModel> Handle(GetWarehouseQuery request, CancellationToken cancellationToken)
        {
            var warehouse = await _context.Warehouses
                                          .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

            if (warehouse == null)
            {
                throw new NotFoundException("Warehouse is not found!");
            }

            var warehouseModel = _mapper.Map<WarehouseModel>(warehouse);

            return warehouseModel;
        }
    }
}
