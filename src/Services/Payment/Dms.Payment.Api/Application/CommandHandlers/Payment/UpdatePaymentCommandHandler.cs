using AutoMapper;
using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Dms.Payment.Domain.Commands.Payment;
using Dms.Payment.Infrastructure.Persistance;

namespace Dms.Payment.Api.Application.CommandHandlers.Payment
{
    public sealed record UpdatePaymentCommandHandler : ICommandHandler<UpdatePaymentCommand, Guid>
    {
        private readonly PaymentDbContext _dbContext;
        private readonly IMapper _mapper;
        public UpdatePaymentCommandHandler(PaymentDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<Guid> Handle(UpdatePaymentCommand request, CancellationToken cancellationToken)
        {
            var entity = await _dbContext.Payments.FindAsync(request.Id, cancellationToken) ?? throw new NotFoundException();

            entity = _mapper.Map(request, entity);

            _dbContext.Payments.Update(entity);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return entity.Id;
        }
    }
}
