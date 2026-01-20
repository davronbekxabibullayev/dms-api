using AutoMapper;
using AutoMapper.QueryableExtensions;
using Dms.Common.Abstractions.Mediator;
using Dms.Payment.Contract.Models;
using Dms.Payment.Domain.Queries.Transaction;
using Dms.Payment.Infrastructure.Persistance;
using Microsoft.EntityFrameworkCore;

namespace Dms.Payment.Api.Application.QueryHandlers.Transaction
{
    public sealed record GetTransactionsQueryHandler : IQueryHandler<GetTransactionsQuery, IEnumerable<TransactionModel>>
    {
        private readonly PaymentDbContext _dbContext;
        private readonly IMapper _mapper;
        public GetTransactionsQueryHandler(PaymentDbContext dbContext, IMapper mapper)
        {
            _mapper = mapper;
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<TransactionModel>> Handle(GetTransactionsQuery request, CancellationToken cancellationToken)
        {
            var models = await _dbContext.Transactions.
                ProjectTo<TransactionModel>(_mapper.ConfigurationProvider).
                ToListAsync(cancellationToken);

            return models;
        }
    }
}
