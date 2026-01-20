using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Dms.Payment.Domain.Commands.Transaction;
using Dms.Payment.Infrastructure.Persistance;

namespace Dms.Payment.Api.Application.CommandHandlers.Transaction
{
    public sealed record DeleteTransactionCommandHandler : ICommandHandler<DeleteTransactionCommand, bool>
    {
        private readonly PaymentDbContext _dbContext;

        public DeleteTransactionCommandHandler(PaymentDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<bool> Handle(DeleteTransactionCommand request, CancellationToken cancellationToken)
        {
            var entity = await _dbContext.Transactions.FindAsync(request.Id, cancellationToken) ?? throw new NotFoundException();

            entity.IsDeleted = true;

            _dbContext.Transactions.Update(entity);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}
