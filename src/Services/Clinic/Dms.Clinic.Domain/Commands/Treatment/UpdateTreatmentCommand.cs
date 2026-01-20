using Dms.Common.Abstractions.Mediator;
using Dms.Common.Enums;

namespace Dms.Clinic.Domain.Commands.Treatment
{
    public sealed record UpdateTreatmentCommand(Guid Id,
                                                    Guid PatientId,
                                                    Guid EmployeeId,
                                                    DateTimeOffset From,
                                                    DateTimeOffset To,
                                                    ReceptStatus Status) : ICommand<Guid>;
}
