using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Dms.Warehouse.Domain.Commands.ProductProvider;
using Dms.Warehouse.Infrastructure.Persistance;
using Microsoft.EntityFrameworkCore;

namespace Dms.Warehouse.Api.Application.CommandHandlers.ProductProvider
{
    public sealed record DeleteProductProviderCommandHandler : ICommandHandler<DeleteProductProviderCommand, bool>
    {
        private readonly IDbContext _context;
        public DeleteProductProviderCommandHandler(IDbContext context)
        {
            _context = context;
        }
        public async Task<bool> Handle(DeleteProductProviderCommand request, CancellationToken cancellationToken)
        {
            var productProvider = await _context.ProductProviders
                                                .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

            if (productProvider == null)
            {
                throw new NotFoundException("Product Provider is not found!");
            }

            productProvider.IsDeleted = true;

            _context.ProductProviders.Update(productProvider);
            var result = await _context.SaveChangesAsync(cancellationToken);

            return result > 0;
        }
    }
}
