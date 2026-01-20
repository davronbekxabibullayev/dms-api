namespace Dms.Clinic.Contracts.Models
{
    public record ClinicPatientModel(Guid Id, Guid PatientId, Guid ClinicId, bool IsMinusAvialable, double Balance);
}
