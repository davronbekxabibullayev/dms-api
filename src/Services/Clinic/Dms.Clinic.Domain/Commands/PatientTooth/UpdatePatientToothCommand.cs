using Dms.Common.Abstractions.Mediator;

namespace Dms.Clinic.Domain.Commands.PatientThooth
{
    public sealed record UpdatePatientToothCommand : ICommand<Guid>
    {
        public Guid Id { get; init; }
        public Guid PatientId { get; init; }
        public Guid ToothId { get; init; }
    }
}
