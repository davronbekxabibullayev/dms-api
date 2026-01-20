using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Dms.Warehouse.Domain.Commands.OutcomeItem;
using Dms.Warehouse.Infrastructure.Persistance;
using Microsoft.EntityFrameworkCore;

namespace Dms.Warehouse.Api.Application.CommandHandlers.OutcomeItem
{
    public sealed record DeleteOutcomeItemCommandHandler : ICommandHandler<DeleteOutcomeItemCommand, bool>
    {
        private readonly IDbContext _context;

        public DeleteOutcomeItemCommandHandler(IDbContext context)
        {
            _context = context;
        }
        public async Task<bool> Handle(DeleteOutcomeItemCommand request, CancellationToken cancellationToken)
        {
            var outcomeItem = await _context.ProductOutcomeItems
                                                  .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

            if (outcomeItem == null)
            {
                throw new NotFoundException("ProductOutcomeItem is not found!");
            }

            outcomeItem.IsDeleted = true;

            _context.ProductOutcomeItems.Update(outcomeItem);
            var result = await _context.SaveChangesAsync(cancellationToken);

            return result > 0;
        }
    }
}
