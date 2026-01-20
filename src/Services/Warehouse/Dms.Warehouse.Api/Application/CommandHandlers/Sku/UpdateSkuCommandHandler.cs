using AutoMapper;
using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Dms.Warehouse.Domain.Commands.Sku;
using Dms.Warehouse.Infrastructure.Persistance;
using Microsoft.EntityFrameworkCore;

namespace Dms.Warehouse.Api.Application.CommandHandlers.Sku
{
    public sealed record UpdateSkuCommandHandler : ICommandHandler<UpdateSkuCommand, Guid>
    {
        private readonly IDbContext _context;
        private readonly IMapper _mapper;

        public UpdateSkuCommandHandler(IDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        public async Task<Guid> Handle(UpdateSkuCommand request, CancellationToken cancellationToken)
        {
            var sku = await _context.Skues
                                    .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

            if (sku == null)
            {
                throw new NotFoundException("Sku is not found!");
            }

            sku = _mapper.Map(request, sku);

            _context.Skues.Update(sku);
            await _context.SaveChangesAsync(cancellationToken);

            return sku.Id;
        }
    }
}
