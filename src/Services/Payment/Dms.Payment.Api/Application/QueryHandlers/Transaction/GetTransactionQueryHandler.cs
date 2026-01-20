using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Dms.Payment.Contract.Models;
using Dms.Payment.Domain.Queries.Transaction;
using Dms.Payment.Infrastructure.Persistance;

namespace Dms.Payment.Api.Application.QueryHandlers.Transaction
{
    public sealed record GetTransactionQueryHandler : IQueryHandler<GetTransactionQuery, TransactionModel>
    {
        private readonly PaymentDbContext _dbContext;
        public GetTransactionQueryHandler(PaymentDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<TransactionModel> Handle(GetTransactionQuery request, CancellationToken cancellationToken)
        {
            var entity = await _dbContext.Transactions.FindAsync(request.Id, cancellationToken) ?? throw new NotFoundException();

            var model = new TransactionModel(entity.PatientId, entity.Amount, entity.Type);

            return model;
        }
    }
}
