namespace Dms.Clinic.Contracts.Models
{
    public record ReceptDentalServiceModel(Guid Id, Guid ReceptId, Guid DentalSeviceId, Guid PatientToothId, string Details);
}
