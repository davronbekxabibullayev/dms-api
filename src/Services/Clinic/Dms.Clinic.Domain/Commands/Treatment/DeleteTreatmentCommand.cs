using Dms.Common.Abstractions.Mediator;

namespace Dms.Clinic.Domain.Commands.Treatment
{
    public sealed record DeleteTreatmentCommand(Guid Id) : ICommand<bool>;
}
