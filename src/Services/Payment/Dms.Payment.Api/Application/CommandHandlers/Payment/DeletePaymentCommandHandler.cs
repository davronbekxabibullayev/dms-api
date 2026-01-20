using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Dms.Payment.Domain.Commands.Payment;
using Dms.Payment.Infrastructure.Persistance;

namespace Dms.Payment.Api.Application.CommandHandlers.Payment
{
    public sealed record DeletePaymentCommandHandler : ICommandHandler<DeletePaymentCommand, bool>
    {
        private readonly PaymentDbContext _dbContext;

        public DeletePaymentCommandHandler(PaymentDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<bool> Handle(DeletePaymentCommand request, CancellationToken cancellationToken)
        {
            var entity = await _dbContext.Payments.FindAsync(request.Id, cancellationToken) ?? throw new NotFoundException();

            entity.IsDeleted = true;

            _dbContext.Payments.Update(entity);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}
