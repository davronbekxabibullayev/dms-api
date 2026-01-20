using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Dms.Payment.Contract.Models;
using Dms.Payment.Domain.Queries.Payment;
using Dms.Payment.Infrastructure.Persistance;

namespace Dms.Payment.Api.Application.QueryHandlers.Payment
{
    public sealed record GetPaymentQueryHandler : IQueryHandler<GetPaymentQuery, PaymentModel>
    {
        private readonly PaymentDbContext _dbContext;
        public GetPaymentQueryHandler(PaymentDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<PaymentModel> Handle(GetPaymentQuery request, CancellationToken cancellationToken)
        {
            var entity = await _dbContext.Payments.FindAsync(request.Id, cancellationToken) ?? throw new NotFoundException();

            var model = new PaymentModel(entity.Amount, entity.InvoiceId, entity.Date,
                entity.Type, entity.Description, entity.Basis);

            return model;
        }
    }
}
