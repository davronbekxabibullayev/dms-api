using Dms.Common.Enums;

namespace Dms.Clinic.Contracts.Models
{
    public record ClinicBankAccountModel(Guid Id, Guid BankId, string Account, AccountType AccountType, Guid ClinicId);
}