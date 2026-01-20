using Dms.Clinic.Domain.Commands.Bank;
using Dms.Clinic.Infrastructure.Persistance;
using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Dms.Clinic.Api.Application.CommandHandlers.Bank
{
    public sealed record UpdateBankCommandHandler : ICommandHandler<UpdateBankCommand, Guid>
    {
        private readonly IDbContext _configuration;
        public UpdateBankCommandHandler(IDbContext configuration)
        {
            _configuration = configuration;
        }
        public async Task<Guid> Handle(UpdateBankCommand request, CancellationToken cancellationToken)
        {
            var bank = await _configuration.Banks
                .FirstOrDefaultAsync(a => a.Id == request.Id, cancellationToken);
            
            if (bank == null)
            {
                throw new NotFoundException();
            }

            bank.Name = request.Name;
            bank.MFI = request.MFI;
            bank.OKED = request.OKED;
            bank.OKONX = request.OKONX;
            bank.INN = request.INN;

            _configuration.Banks.Update(bank);
            await _configuration.SaveChangesAsync(cancellationToken);

            return bank.Id;
        }
    }
}
