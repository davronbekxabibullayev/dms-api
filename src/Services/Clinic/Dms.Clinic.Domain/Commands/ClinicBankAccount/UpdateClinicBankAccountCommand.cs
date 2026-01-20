using Dms.Common.Abstractions.Mediator;
using Dms.Common.Enums;

namespace Dms.Clinic.Domain.Commands.ClinicBankAccount
{
    public sealed record UpdateClinicBankAccountCommand : ICommand<Guid>
    {
        public Guid Id { get; init; }
        public Guid BankId { get; init; }
        public string Account { get; init; }
        public AccountType AccountType { get; init; }
        public Guid ClinicId { get; init; }
    }
}
