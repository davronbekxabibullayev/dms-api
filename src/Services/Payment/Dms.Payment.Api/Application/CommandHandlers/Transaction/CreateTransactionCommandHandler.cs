using AutoMapper;
using Dms.Common.Abstractions.Mediator;
using Dms.Payment.Domain.Commands.Transaction;
using Dms.Payment.Infrastructure.Persistance;

namespace Dms.Transaction.Api.Application.CommandHandlers.Transaction
{
    public class CreateTransactionCommandHandler : ICommandHandler<CreateTransactionCommand, Guid>
    {
        private readonly PaymentDbContext _dbContext;
        private readonly IMapper _mapper;
        public CreateTransactionCommandHandler(PaymentDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<Guid> Handle(CreateTransactionCommand request, CancellationToken cancellationToken)
        {
            var entity = _mapper.Map(request, new Payment.Domain.Entities.Transaction());

            await _dbContext.Transactions.AddAsync(entity, cancellationToken);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return entity.Id;
        }
    }
}
