using Dms.Common.Abstractions.Mediator;
using Dms.Common.Enums;

namespace Dms.Clinic.Domain.Commands.Treatment
{
    public sealed record CreateTreatmentCommand(Guid PatientId,
                                                    Guid EmployeeId,
                                                    DateTimeOffset From,
                                                    DateTimeOffset To,
                                                    ReceptStatus Status) : ICommand<Guid>;
}
