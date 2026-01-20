using AutoMapper;
using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Dms.Warehouse.Domain.Commands.OutcomeItem;
using Dms.Warehouse.Infrastructure.Persistance;
using Microsoft.EntityFrameworkCore;

namespace Dms.Warehouse.Api.Application.CommandHandlers.OutcomeItem
{
    public sealed record UpdateOutcomeItemCommandHandler : ICommandHandler<UpdateOutcomeItemCommand, Guid>
    {
        private readonly IDbContext _context;
        private readonly IMapper _mapper;

        public UpdateOutcomeItemCommandHandler(IDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        public async Task<Guid> Handle(UpdateOutcomeItemCommand request, CancellationToken cancellationToken)
        {
            var outcomeItem = await _context.ProductOutcomeItems
                                                 .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

            if (outcomeItem == null)
            {
                throw new NotFoundException("ProductOutcomeItem is not found!");
            }

            if (!await _context.Products.AnyAsync(x => x.Id == request.ProductId, cancellationToken))
            {
                throw new NotFoundException("Product is not found!");
            }

            if (!await _context.ProductOutcomes.AnyAsync(x => x.Id == request.ProductOutcomeId, cancellationToken))
            {
                throw new NotFoundException("ProductOutcome is not found!");
            }

            outcomeItem = _mapper.Map(request, outcomeItem);

            _context.ProductOutcomeItems.Update(outcomeItem);
            await _context.SaveChangesAsync(cancellationToken);

            return outcomeItem.Id;
        }
    }
}
