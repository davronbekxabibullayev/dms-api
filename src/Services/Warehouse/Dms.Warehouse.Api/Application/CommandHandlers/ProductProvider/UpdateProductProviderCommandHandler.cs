using AutoMapper;
using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Dms.Warehouse.Domain.Commands.ProductProvider;
using Dms.Warehouse.Infrastructure.Persistance;
using Microsoft.EntityFrameworkCore;

namespace Dms.Warehouse.Api.Application.CommandHandlers.ProductProvider
{
    public sealed record UpdateProductProviderCommandHandler : ICommandHandler<UpdateProductProviderCommand, Guid>
    {
        private readonly IDbContext _context;
        private readonly IMapper _mapper;

        public UpdateProductProviderCommandHandler(IDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        public async Task<Guid> Handle(UpdateProductProviderCommand request, CancellationToken cancellationToken)
        {
            var productProvider = await _context.ProductProviders
                                                .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

            if (productProvider == null)
            {
                throw new NotFoundException("Product Provider is not found!");
            }

            if (await _context.ProductProviders.AnyAsync(x => (x.Code == request.Code || x.Name == request.Name) && x.Id != request.Id))
            {
                throw new DublicationException("Product Provider");
            }

            productProvider = _mapper.Map(request, productProvider);

            _context.ProductProviders.Update(productProvider);
            await _context.SaveChangesAsync(cancellationToken);

            return productProvider.Id;
        }
    }
}
