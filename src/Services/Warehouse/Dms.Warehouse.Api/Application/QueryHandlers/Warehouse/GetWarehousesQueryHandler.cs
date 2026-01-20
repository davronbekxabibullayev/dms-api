using AutoMapper;
using AutoMapper.QueryableExtensions;
using Dms.Common.Abstractions.Mediator;
using Dms.Warehouse.Contracts.Models;
using Dms.Warehouse.Domain.Queries.Warehouse;
using Dms.Warehouse.Infrastructure.Persistance;

namespace Dms.Warehouse.Api.Application.QueryHandlers.Warehouse
{
    public sealed record GetWarehousesQueryHandler : IQueryHandler<GetWarehousesQuery, IEnumerable<WarehouseModel>>
    {
        private readonly IDbContext _context;
        private readonly IMapper _mapper;

        public GetWarehousesQueryHandler(IDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        public Task<IEnumerable<WarehouseModel>> Handle(GetWarehousesQuery request, CancellationToken cancellationToken)
        {
            var warehouseModels = _context.Warehouses.ProjectTo<WarehouseModel>(_mapper.ConfigurationProvider).AsEnumerable();

            return Task.FromResult(warehouseModels);
        }
    }
}
