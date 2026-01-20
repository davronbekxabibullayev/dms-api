using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Dms.Payment.Contract.Models;
using Dms.Payment.Domain.Queries.Invoice;
using Dms.Payment.Infrastructure.Persistance;

namespace Dms.Payment.Api.Application.QueryHandlers.Invoice
{
    public sealed record GetInvoiceQueryHandler : IQueryHandler<GetInvoiceQuery, InvoiceModel>
    {
        private readonly PaymentDbContext _dbContext;
        public GetInvoiceQueryHandler(PaymentDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<InvoiceModel> Handle(GetInvoiceQuery request, CancellationToken cancellationToken)
        {
            var entity = await _dbContext.Invoices.FindAsync(request.Id, cancellationToken) ?? throw new NotFoundException();
            var model = new InvoiceModel(entity.ReceptId, entity.Date, entity.Price, entity.EmployeeId,
                entity.Discont, entity.DiscontType, entity.TotalPrice);

            return model;
        }
    }
}
