using Dms.Clinic.Domain.Commands.Bank;
using Dms.Clinic.Infrastructure.Persistance;
using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Dms.Clinic.Api.Application.CommandHandlers.Bank
{
    public sealed record UpdateBankAddressCommandHandler : ICommandHandler<UpdateBankAddressCommand, Guid>
    {
        private readonly IDbContext _dbContext;
        public UpdateBankAddressCommandHandler(IDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<Guid> Handle(UpdateBankAddressCommand request, CancellationToken cancellationToken)
        {
            var bankAddress = await _dbContext.BankAddresses
                .FirstOrDefaultAsync(a => a.Id == request.Id, cancellationToken);

            if (bankAddress == null)
            {
                throw new NotFoundException();
            }

            bankAddress.AddressLine1 = request.AddressLine1;
            bankAddress.AddressLine2 = request.AddressLine2;
            bankAddress.AddressType = request.AddressType;
            bankAddress.BankId = request.BankId;
            bankAddress.CityId = request.CityId;


            _dbContext.BankAddresses.Update(bankAddress);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return bankAddress.Id;
        }
    }
}
