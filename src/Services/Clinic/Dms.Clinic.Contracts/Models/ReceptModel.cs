using Dms.Common.Enums;

namespace Dms.Clinic.Contracts.Models
{
    public record ReceptModel(Guid Id, Guid PatientId,
                                Guid DoctorId,
                                Guid? ClinicId,
                                Guid TreatmentId,
                                Guid AppointmentId,
                                string Description,
                                ReceptStatus Status,
                                DateTimeOffset Date);
}
