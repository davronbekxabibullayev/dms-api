using Dms.Common.Abstractions.Mediator;

namespace Dms.Clinic.Domain.Commands.ClinicPatient
{
    public sealed record UpdateClinicPatientCommand(Guid Id, Guid ClinicId, Guid PatientId) : ICommand<Guid>;
}
