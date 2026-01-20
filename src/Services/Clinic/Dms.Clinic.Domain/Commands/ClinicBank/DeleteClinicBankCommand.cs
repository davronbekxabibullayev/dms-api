using Dms.Common.Abstractions.Mediator;

namespace Dms.Clinic.Domain.Commands.ClinicBank
{
    public sealed record DeleteClinicBankCommand(Guid Id) : ICommand<Guid>;
}
