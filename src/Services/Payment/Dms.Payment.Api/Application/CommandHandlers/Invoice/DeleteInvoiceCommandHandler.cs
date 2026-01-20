using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Dms.Payment.Domain.Commands.Invoice;
using Dms.Payment.Infrastructure.Persistance;

namespace Dms.Payment.Api.Application.CommandHandlers.Invoice
{
    public sealed record DeleteInvoiceCommandHandler : ICommandHandler<DeleteInvoiceCommand, bool>
    {
        private readonly PaymentDbContext _dbContext;

        public DeleteInvoiceCommandHandler(PaymentDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<bool> Handle(DeleteInvoiceCommand request, CancellationToken cancellationToken)
        {
            var entity = await _dbContext.Invoices.FindAsync(request.Id, cancellationToken) ?? throw new NotFoundException();

            entity.IsDeleted = true;

            _dbContext.Invoices.Update(entity);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}
