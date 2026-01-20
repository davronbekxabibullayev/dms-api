using Dms.Common.Abstractions.Mediator;

namespace Dms.Clinic.Domain.Commands.ClinicBank
{
    public sealed record CreateClinicBankCommand : ICommand<Guid>
    {
        public Guid ClinicId { get; init; }
        public Guid BankId { get; init; }
    }
}
