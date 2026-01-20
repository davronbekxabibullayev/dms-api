using Dms.Clinic.Contracts.Models;
using Dms.Clinic.Domain.Queries.Bank;
using Dms.Clinic.Infrastructure.Persistance;
using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Dms.Clinic.Api.Application.QueryHandlers.Bank
{
    public class GetBankQueryHandler : IQueryHandler<GetBankQuery, BankModel>
    {
        private readonly IDbContext _clinicDbContext;
        public GetBankQueryHandler(IDbContext clinicDbContext)
        {
            _clinicDbContext = clinicDbContext;
        }

        public async Task<BankModel> Handle(GetBankQuery request, CancellationToken cancellationToken)
        {
            var Bank = await _clinicDbContext.Banks.FirstOrDefaultAsync(a => a.Id == request.Id, cancellationToken);

            if (Bank == null)
            {
                throw new NotFoundException("\"The bank that you are searching\"'s");
            }

            var viewModelBank = new BankModel(Bank.Id, Bank.Name, Bank.MFI, Bank.OKED, Bank.OKONX, Bank.INN);

            return viewModelBank;
        }


    }
}
