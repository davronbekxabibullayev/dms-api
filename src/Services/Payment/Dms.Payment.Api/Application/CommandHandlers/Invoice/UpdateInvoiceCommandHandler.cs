using AutoMapper;
using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Dms.Payment.Domain.Commands.Invoice;
using Dms.Payment.Infrastructure.Persistance;

namespace Dms.Payment.Api.Application.CommandHandlers.Invoice
{
    public sealed record UpdateInvoiceCommandHandler : ICommandHandler<UpdateInvoiceCommand, Guid>
    {
        private readonly PaymentDbContext _dbContext;
        private readonly IMapper _mapper;
        public UpdateInvoiceCommandHandler(PaymentDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<Guid> Handle(UpdateInvoiceCommand request, CancellationToken cancellationToken)
        {
            var entity = await _dbContext.Invoices.FindAsync(request.Id, cancellationToken) ?? throw new NotFoundException();
            entity = _mapper.Map(request, entity);

            _dbContext.Invoices.Update(entity);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return entity.Id;
        }
    }
}
