using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Dms.Warehouse.Domain.Commands.Warehouse;
using Dms.Warehouse.Infrastructure.Persistance;
using Microsoft.EntityFrameworkCore;

namespace Dms.Warehouse.Api.Application.CommandHandlers.Warehouse
{
    public sealed record DeleteWarehouseCommandHandler : ICommandHandler<DeleteWarehouseCommand, bool>
    {
        private readonly IDbContext _context;

        public DeleteWarehouseCommandHandler(IDbContext context)
        {
            _context = context;
        }
        public async Task<bool> Handle(DeleteWarehouseCommand request, CancellationToken cancellationToken)
        {
            var warehouse = await _context.Warehouses
                                          .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

            if (warehouse == null)
            {
                throw new NotFoundException("Warehouse is not found!");
            }

            warehouse.IsDeleted = true;

            _context.Warehouses.Update(warehouse);
            var result = await _context.SaveChangesAsync(cancellationToken);

            return result > 0;
        }
    }
}
