using AutoMapper;
using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Dms.Warehouse.Domain.Commands.ProductProvider;
using Dms.Warehouse.Infrastructure.Persistance;
using Microsoft.EntityFrameworkCore;

namespace Dms.Warehouse.Api.Application.CommandHandlers.ProductProvider
{
    public sealed record CreateProductProviderCommandHandler : ICommandHandler<CreateProductProviderCommand, Guid>
    {
        private readonly IDbContext _context;
        private readonly IMapper _mapper;

        public CreateProductProviderCommandHandler(IDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        public async Task<Guid> Handle(CreateProductProviderCommand request, CancellationToken cancellationToken)
        {
            var productProvider = await _context.ProductProviders
                                                .FirstOrDefaultAsync(x => x.Name == request.Name
                                                                       || x.Code == request.Code, cancellationToken);

            if (productProvider != null)
            {
                throw new DublicationException("Product Provider");
            }

            productProvider = _mapper.Map(request, productProvider);

            await _context.ProductProviders.AddAsync(productProvider, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return productProvider.Id;
        }
    }
}
