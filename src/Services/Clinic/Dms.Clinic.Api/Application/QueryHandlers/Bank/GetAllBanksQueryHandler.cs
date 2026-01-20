using Dms.Clinic.Contracts.Models;
using Dms.Clinic.Domain.Queries.Bank;
using Dms.Clinic.Infrastructure.Persistance;
using Dms.Common.Abstractions.Mediator;

namespace Dms.Clinic.Api.Application.QueryHandlers.Bank
{
    public class GetAllBanksQueryHandler : IQueryHandler<GetAllBanksQuery, IEnumerable<BankModel>>
    {
        private readonly IDbContext _clinicDbContext;
        public GetAllBanksQueryHandler(IDbContext clinicDbContext)
        {
            _clinicDbContext = clinicDbContext;
        }
        public Task<IEnumerable<BankModel>> Handle(GetAllBanksQuery request, CancellationToken cancellationToken)
        {
            var banks = _clinicDbContext.Banks.Select(a =>
                new BankModel
                (a.Id,
                    a.Name,
                    a.MFI,
                    a.INN,
                    a.OKED,
                    a.OKONX
                )).AsEnumerable();

            return Task.FromResult(banks);
        }

    }
}
