using Dms.Common.Enums;

namespace Dms.Clinic.Contracts.Models
{
    public record TreatmentModel(Guid Id, Guid PatientId,
                                    Guid EmployeeId,
                                    DateTimeOffset From,
                                    DateTimeOffset To,
                                    ReceptStatus Status);
}
