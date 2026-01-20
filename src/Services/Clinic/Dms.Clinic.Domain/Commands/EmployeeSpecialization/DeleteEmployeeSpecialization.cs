using Dms.Common.Abstractions.Mediator;
using MediatR;

namespace Dms.Clinic.Domain.Commands.DoctorSpecialization
{
    public sealed record DeleteEmployeeSpecialization(Guid Id) : ICommand<Unit>;
}
