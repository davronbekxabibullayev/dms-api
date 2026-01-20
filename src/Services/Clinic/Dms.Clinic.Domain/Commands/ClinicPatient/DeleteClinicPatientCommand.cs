using Dms.Common.Abstractions.Mediator;

namespace Dms.Clinic.Domain.Commands.ClinicPatient
{
    public sealed record DeleteClinicPatientCommand(Guid Id) : ICommand<Guid>;
}
