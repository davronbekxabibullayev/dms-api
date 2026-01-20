using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Dms.Warehouse.Domain.Commands.Product;
using Dms.Warehouse.Infrastructure.Persistance;
using Microsoft.EntityFrameworkCore;

namespace Dms.Warehouse.Api.Application.CommandHandlers.Product
{
    public sealed record DeleteProductCommandHandler : ICommandHandler<DeleteProductCommand, bool>
    {
        private readonly IDbContext _context;
        public DeleteProductCommandHandler(IDbContext context)
        {
            _context = context;
        }
        public async Task<bool> Handle(DeleteProductCommand request, CancellationToken cancellationToken)
        {
            var product = await _context.Products.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

            if (product == null)
            {
                throw new NotFoundException("Product is not found!");
            }

            _context.Products.Remove(product);
            var result = await _context.SaveChangesAsync(cancellationToken);

            return result > 0;
        }
    }
}
