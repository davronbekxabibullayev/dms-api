using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Dms.Warehouse.Domain.Commands.Sku;
using Dms.Warehouse.Infrastructure.Persistance;
using Microsoft.EntityFrameworkCore;

namespace Dms.Warehouse.Api.Application.CommandHandlers.Sku
{
    public sealed record DeleteSkuCommandHandler : ICommandHandler<DeleteSkuCommand, bool>
    {
        private readonly IDbContext _context;

        public DeleteSkuCommandHandler(IDbContext context)
        {
            _context = context;
        }
        public async Task<bool> Handle(DeleteSkuCommand request, CancellationToken cancellationToken)
        {
            var sku = await _context.Skues
                                    .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

            if (sku == null)
            {
                throw new NotFoundException("Sku is not found!");
            }

            sku.IsDeleted = true;

            _context.Skues.Update(sku);
            var result = await _context.SaveChangesAsync(cancellationToken);

            return result > 0;
        }
    }
}
