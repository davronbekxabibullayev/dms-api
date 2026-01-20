using Dms.Common.Abstractions.Mediator;

namespace Dms.Clinic.Domain.Commands.PatientThooth
{
    public sealed record CreatePatientToothCommand : ICommand<Guid>
    {
        public Guid PatientId { get; init; }
        public Guid ToothId { get; init; }
    }
}
