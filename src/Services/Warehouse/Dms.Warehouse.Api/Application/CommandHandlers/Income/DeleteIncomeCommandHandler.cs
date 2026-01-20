using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Dms.Warehouse.Domain.Commands.Income;
using Dms.Warehouse.Infrastructure.Persistance;
using Microsoft.EntityFrameworkCore;

namespace Dms.Warehouse.Api.Application.CommandHandlers.Income
{
    public sealed record DeleteIncomeCommandHandler : ICommandHandler<DeleteIncomeCommand, bool>
    {
        private readonly IDbContext _context;

        public DeleteIncomeCommandHandler(IDbContext context)
        {
            _context = context;
        }
        public async Task<bool> Handle(DeleteIncomeCommand request, CancellationToken cancellationToken)
        {
            var income = await _context.ProductIncomes
                                              .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

            if (income == null)
            {
                throw new NotFoundException("ProductIncome is not found!");
            }

            income.IsDeleted = true;

            _context.ProductIncomes.Update(income);
            var result = await _context.SaveChangesAsync(cancellationToken);

            return result > 0;
        }
    }
}
