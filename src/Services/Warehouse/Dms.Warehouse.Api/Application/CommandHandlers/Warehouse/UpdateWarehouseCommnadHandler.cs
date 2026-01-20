using AutoMapper;
using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Dms.Warehouse.Domain.Commands.Warehouse;
using Dms.Warehouse.Infrastructure.Persistance;
using Microsoft.EntityFrameworkCore;

namespace Dms.Warehouse.Api.Application.CommandHandlers.Warehouse
{
    public sealed record UpdateWarehouseCommnadHandler : ICommandHandler<UpdateWareHouseCommand, Guid>
    {
        private readonly IDbContext _context;
        private readonly IMapper _mapper;

        public UpdateWarehouseCommnadHandler(IDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        public async Task<Guid> Handle(UpdateWareHouseCommand request, CancellationToken cancellationToken)
        {
            var warehouse = await _context.Warehouses
                                          .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

            if (warehouse == null)
            {
                throw new NotFoundException("Warehouse is not found!");
            }

            warehouse = _mapper.Map(request, warehouse);

            _context.Warehouses.Update(warehouse);
            await _context.SaveChangesAsync(cancellationToken);

            return warehouse.Id;
        }
    }
}
