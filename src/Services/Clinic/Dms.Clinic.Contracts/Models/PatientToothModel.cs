namespace Dms.Clinic.Contracts.Models
{
    public record PatientToothModel(Guid Id, Guid PatientId, Guid ToothId, string ImageUrl);
}
