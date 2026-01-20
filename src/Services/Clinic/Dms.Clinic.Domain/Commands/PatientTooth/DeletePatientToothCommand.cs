using Dms.Common.Abstractions.Mediator;

namespace Dms.Clinic.Domain.Commands.PatientThooth
{
    public sealed record DeletePatientToothCommand(Guid Id) : ICommand<Guid>;
}
