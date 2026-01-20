using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Dms.Warehouse.Domain.Commands.IncomeItem;
using Dms.Warehouse.Infrastructure.Persistance;
using Microsoft.EntityFrameworkCore;

namespace Dms.Warehouse.Api.Application.CommandHandlers.IncomeItem
{
    public sealed record DeleteIncomeItemCommandHandler : ICommandHandler<DeleteIncomeItemCommand, bool>
    {
        private readonly IDbContext _context;

        public DeleteIncomeItemCommandHandler(IDbContext context)
        {
            _context = context;
        }
        public async Task<bool> Handle(DeleteIncomeItemCommand request, CancellationToken cancellationToken)
        {
            var incomeItem = await _context.ProductIncomeItems
                                                  .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

            if (incomeItem == null)
            {
                throw new NotFoundException("ProductIncomeItem is not found!");
            }

            incomeItem.IsDeleted = true;

            _context.ProductIncomeItems.Update(incomeItem);
            var result = await _context.SaveChangesAsync(cancellationToken);

            return result > 0;
        }
    }
}
