using Dms.Clinic.Domain.Commands.Bank;
using Dms.Clinic.Infrastructure.Persistance;
using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Dms.Clinic.Api.Application.CommandHandlers.Bank
{
    public sealed record CreateBankCommandHandler : ICommandHandler<CreateBankCommand, Guid>
    {
        private readonly IDbContext _clinicDbContext;
        public CreateBankCommandHandler(IDbContext clinicDbContext)
        {
            _clinicDbContext = clinicDbContext;
        }
        public async Task<Guid> Handle(CreateBankCommand reaquest, CancellationToken cancellationToken)
        {
            var bank = await _clinicDbContext.Banks
                .FirstOrDefaultAsync(a => a.MFI == reaquest.MFI
                || a.INN == reaquest.INN
                || a.Name == reaquest.Name, cancellationToken);

            if (bank is not null)
            {
                throw new AlreadyExistException("Bank");
            }

            var newBank = new Domain.Entities.Bank()
            {
                Name = reaquest.Name,
                MFI = reaquest.MFI,
                OKED = reaquest.OKED,
                OKONX = reaquest.OKONX,
                INN = reaquest.INN
            };

            await _clinicDbContext.Banks.AddAsync(newBank, cancellationToken);
            await _clinicDbContext.SaveChangesAsync(cancellationToken);

            return newBank.Id;
        }
    }
}
