using AutoMapper;
using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Dms.Warehouse.Domain.Commands.Sku;
using Dms.Warehouse.Infrastructure.Persistance;
using Microsoft.EntityFrameworkCore;

namespace Dms.Warehouse.Api.Application.CommandHandlers.Sku
{
    public sealed record CreateSkuCommandHandler : ICommandHandler<CreateSkuCommand, Guid>
    {
        private readonly IDbContext _context;
        private readonly IMapper _mapper;

        public CreateSkuCommandHandler(IDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        public async Task<Guid> Handle(CreateSkuCommand request, CancellationToken cancellationToken)
        {
            var sku = await _context.Skues
                                    .FirstOrDefaultAsync(x => x.Number == Guid.NewGuid().ToString(), cancellationToken);

            if (sku != null)
            {
                throw new DublicationException("Sku");
            }

            if (!await _context.Products.AnyAsync(x => x.Id == request.ProductId, cancellationToken))
            {
                throw new NotFoundException("Product is not found!");
            }

            if (!await _context.MeasurementUnits.AnyAsync(x => x.Id == request.ProductId, cancellationToken))
            {
                throw new NotFoundException("MeasurementUnit is not found!");
            }

            sku = _mapper.Map(request, sku);
            sku.Number = Guid.NewGuid().ToString();

            await _context.Skues.AddAsync(sku, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return sku.Id;
        }
    }
}
