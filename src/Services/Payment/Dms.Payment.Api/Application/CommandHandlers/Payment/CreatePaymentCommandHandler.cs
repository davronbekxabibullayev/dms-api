using AutoMapper;
using Dms.Common.Abstractions.Mediator;
using Dms.Payment.Domain.Commands.Payment;
using Dms.Payment.Infrastructure.Persistance;

namespace Dms.Payment.Api.Application.CommandHandlers.Payment
{
    public sealed record CreatePaymentCommandHandler : ICommandHandler<CreatePaymentCommand, Guid>
    {
        private readonly PaymentDbContext _dbContext;
        private readonly IMapper _mapper;
        public CreatePaymentCommandHandler(PaymentDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<Guid> Handle(CreatePaymentCommand request, CancellationToken cancellationToken)
        {
            var entity = _mapper.Map(request, new Domain.Entities.Payment());

            await _dbContext.Payments.AddAsync(entity, cancellationToken);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return entity.Id;
        }
    }
}
