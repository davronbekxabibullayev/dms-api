using Dms.Clinic.Domain.Commands.Bank;
using Dms.Clinic.Domain.Entities;
using Dms.Clinic.Infrastructure.Persistance;
using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Dms.Clinic.Api.Application.CommandHandlers.Bank
{
    public sealed record CreateBankAddressCommandHandler : ICommandHandler<CreateBankAddressCommand, Guid>
    {
        private readonly IDbContext _clinicDbContext;
        public CreateBankAddressCommandHandler(IDbContext clinicDbContext)
        {
            _clinicDbContext = clinicDbContext;
        }
        public async Task<Guid> Handle(CreateBankAddressCommand request, CancellationToken cancellationToken)
        {
            var addresss = await _clinicDbContext.BankAddresses
                .FirstOrDefaultAsync(a => a.BankId == request.BankId 
                && a.AddressLine1 == request.AddressLine1, cancellationToken);

            if (addresss != null)
            {
                throw new DublicationException("This BankAddress has already been exist!");
            }

            var bankAddress = new BankAddress
            {
                AddressLine1 = request.AddressLine1,
                AddressLine2 = request.AddressLine2,
                CityId = request.CityId,
                BankId = request.BankId,
                AddressType = request.AddressType
            };

            await _clinicDbContext.BankAddresses.AddAsync(bankAddress, cancellationToken);
            await _clinicDbContext.SaveChangesAsync(cancellationToken);

            return bankAddress.Id;
        }
    }
}
