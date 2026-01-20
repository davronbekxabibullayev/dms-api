using Dms.Clinic.Contracts.Models;
using Dms.Common.Abstractions.Mediator;

namespace Dms.Clinic.Domain.Queries.ClinicBankAccount
{
    public record GetClinicBankAccount(Guid Id) : IQuery<ClinicBankAccountModel>;
}
