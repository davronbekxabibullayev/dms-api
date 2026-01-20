using AutoMapper;
using Dms.Common.Abstractions.Mediator;
using Dms.Payment.Domain.Commands.Invoice;
using Dms.Payment.Infrastructure.Persistance;

namespace Dms.Invoice.Api.Application.CommandHandlers.Invoice
{
    public sealed record CreateInvoiceCommandHandler : ICommandHandler<CreateInvoiceCommand, Guid>
    {
        private readonly PaymentDbContext _dbContext;
        private readonly IMapper _mapper;
        public CreateInvoiceCommandHandler(PaymentDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<Guid> Handle(CreateInvoiceCommand request, CancellationToken cancellationToken)
        {
            var entity = _mapper.Map(request, new Payment.Domain.Entities.Invoice());

            await _dbContext.Invoices.AddAsync(entity, cancellationToken);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return entity.Id;
        }
    }
}
