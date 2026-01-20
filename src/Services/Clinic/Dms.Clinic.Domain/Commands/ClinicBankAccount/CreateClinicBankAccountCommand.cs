
using Dms.Common.Abstractions.Mediator;
using Dms.Common.Enums;
using System.ComponentModel.DataAnnotations;

namespace Dms.Clinic.Domain.Commands.ClinicBankAccount
{
    public sealed record CreateClinicBankAccountCommand([Required] Guid ClinicId,
        [Required] Guid BankId,
        string Account,
        AccountType AccountType) : ICommand<Guid>;
}
