using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Dms.Warehouse.Domain.Commands.Outcome;
using Dms.Warehouse.Infrastructure.Persistance;
using Microsoft.EntityFrameworkCore;

namespace Dms.Warehouse.Api.Application.CommandHandlers.Outcome
{
    public sealed record DeleteOutcomeCommandHandler : ICommandHandler<DeleteOutcomeCommand, bool>
    {
        private readonly IDbContext _context;

        public DeleteOutcomeCommandHandler(IDbContext context)
        {
            _context = context;
        }
        public async Task<bool> Handle(DeleteOutcomeCommand request, CancellationToken cancellationToken)
        {
            var outcome = await _context.ProductOutcomes
                                              .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

            if (outcome == null)
            {
                throw new NotFoundException("ProductOutcome is not found!");
            }

            outcome.IsDeleted = true;

            _context.ProductOutcomes.Update(outcome);
            var result = await _context.SaveChangesAsync(cancellationToken);

            return result > 0;
        }
    }
}
