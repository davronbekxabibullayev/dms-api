using Dms.Common.Abstractions.Mediator;

namespace Dms.Clinic.Domain.Commands.ClinicBankAccount
{
    public sealed record DeleteClinicBankAccountCommand(Guid Id) : ICommand<Guid>;
}
