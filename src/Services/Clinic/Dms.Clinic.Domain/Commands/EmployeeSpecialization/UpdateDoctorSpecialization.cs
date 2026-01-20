using Dms.Common.Abstractions.Mediator;

namespace Dms.Clinic.Domain.Commands.DoctorSpecialization
{
    public sealed record UpdateDoctorSpecialization(Guid DoctorId,
                                                    Guid SpecializationId) : ICommand<Guid>;
}
