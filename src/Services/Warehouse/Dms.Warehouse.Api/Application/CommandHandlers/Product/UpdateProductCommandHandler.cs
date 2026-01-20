using AutoMapper;
using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Dms.Warehouse.Domain.Commands.Product;
using Dms.Warehouse.Infrastructure.Persistance;
using Microsoft.EntityFrameworkCore;

namespace Dms.Warehouse.Api.Application.CommandHandlers.Product
{
    public sealed record UpdateProductCommandHandler : ICommandHandler<UpdateProductCommand, Guid>
    {
        private readonly IDbContext _context;
        private readonly IMapper _mapper;

        public UpdateProductCommandHandler(IDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        public async Task<Guid> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
        {
            var product = await _context.Products
                                        .FirstOrDefaultAsync(x => x.Name == request.Name, cancellationToken);

            if (product == null)
            {
                throw new NotFoundException("Product is not found!");
            }

            if (await _context.Products.AnyAsync(x => x.Name == request.Name && x.Id != request.Id, cancellationToken))
            {
                throw new DublicationException("Product");
            }

            product = _mapper.Map(request, product);

            _context.Products.Update(product);
            await _context.SaveChangesAsync(cancellationToken);

            return product.Id;
        }
    }
}
