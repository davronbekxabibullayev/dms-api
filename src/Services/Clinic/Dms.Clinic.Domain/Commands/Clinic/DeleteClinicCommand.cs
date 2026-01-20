using Dms.Common.Abstractions.Mediator;

namespace Dms.Clinic.Domain.Commands.Clinic
{
    public sealed record DeleteClinicCommand(Guid Id) : ICommand<bool>;
}
