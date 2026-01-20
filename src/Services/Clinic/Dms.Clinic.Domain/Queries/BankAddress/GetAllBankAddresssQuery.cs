using Dms.Clinic.Contracts.Models;
using Dms.Common.Abstractions.Mediator;

namespace Dms.Clinic.Domain.Queries.Bank

{
    public sealed record GetAllBankAddresssQuery : IQuery<IEnumerable<BankAddressModel>>;
}
