using Dms.Clinic.Domain.Commands.Bank;
using Dms.Clinic.Infrastructure.Persistance;
using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Dms.Clinic.Api.Application.CommandHandlers.Bank
{
    public sealed record DeleteBankCommandHandler : ICommandHandler<DeleteBankCommand, bool>
    {
        private readonly IDbContext _clinicDbContext;
        public DeleteBankCommandHandler(IDbContext clinicDbContext)
        {
            _clinicDbContext = clinicDbContext;
        }
        public async Task<bool> Handle(DeleteBankCommand reaquest, CancellationToken cancellationToken)
        {
            var bank = await _clinicDbContext.Banks
                .FirstOrDefaultAsync(a => a.Id == reaquest.Id, cancellationToken);

            if (bank.Name is null)
            {
                throw new AlreadyExistException("Bank");
            }

            bank.IsDeleted = true;

            _clinicDbContext.Banks.Update(bank);
            var result = await _clinicDbContext.SaveChangesAsync(cancellationToken);

            return result > 0;
        }
    }
}
