using Dms.Common.Abstractions.Mediator;

namespace Dms.Clinic.Domain.Commands.ClinicBank
{
    public sealed record UpdateClinicBankCommand : ICommand<Guid>
    {
        public Guid Id { get; init; }
        public Guid ClinicId { get; init; }
        public Guid BankId { get; init; }
    }
}
