using Dms.Common.Abstractions.Mediator;

namespace Dms.Clinic.Domain.Commands.ClinicPatient
{
    public sealed record CreateClinicPatientCommand : ICommand<Guid>
    {
        public Guid ClinicId { get; init; }
        public Guid PatientId { get; init; }
    }
}
