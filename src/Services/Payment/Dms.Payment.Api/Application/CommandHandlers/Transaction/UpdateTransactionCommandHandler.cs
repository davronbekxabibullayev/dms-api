using AutoMapper;
using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Dms.Payment.Domain.Commands.Transaction;
using Dms.Payment.Infrastructure.Persistance;

namespace Dms.Transaction.Api.Application.CommandHandlers.Transaction
{
    public sealed record UpdateTransactionCommandHandler : ICommandHandler<UpdateTransactionCommand, Guid>
    {
        private readonly PaymentDbContext _dbContext;
        private readonly IMapper _mapper;
        public UpdateTransactionCommandHandler(PaymentDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<Guid> Handle(UpdateTransactionCommand request, CancellationToken cancellationToken)
        {
            var entity = await _dbContext.Transactions.FindAsync(request.Id, cancellationToken) ?? throw new NotFoundException();

            entity = _mapper.Map(request, entity);

            _dbContext.Transactions.Update(entity);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return entity.Id;
        }
    }
}
