using Dms.Clinic.Domain.Commands.Bank;
using Dms.Clinic.Infrastructure.Persistance;
using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Dms.Clinic.Api.Application.CommandHandlers.Bank
{
    public sealed record DeleteBankAddressCommandHandler : ICommandHandler<DeleteBankAddressCommand, bool>
    {
        private readonly IDbContext _clinicDbContext;
        public DeleteBankAddressCommandHandler(IDbContext clinicDbContext)
        {
            _clinicDbContext = clinicDbContext;
        }
        public async Task<bool> Handle(DeleteBankAddressCommand reaquest, CancellationToken cancellationToken)
        {
            var bankAddress = await _clinicDbContext.BankAddresses
                .FirstOrDefaultAsync(a => a.Id == reaquest.Id, cancellationToken);

            if (bankAddress is null)
            {
                throw new AlreadyExistException("Bank");
            }

            _clinicDbContext.BankAddresses.Remove(bankAddress);
            var result = await _clinicDbContext.SaveChangesAsync(cancellationToken);

            return result > 0;
        }
    }
}
