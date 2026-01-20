using Dms.Common.Abstractions.Mediator;
using Dms.Common.Enums;

namespace Dms.Clinic.Domain.Commands.Recept
{
    public sealed record UpdateReceptCommand : ICommand<Guid>
    {
        public Guid Id { get; init; }
        public Guid PatientId { get; init; }
        public Guid EmployeeId { get; init; }
        public Guid? ClinicId { get; init; }
        public Guid? TreatmentId { get; init; }
        public Guid AppointmentId { get; init; }
        public string Description { get; init; }
        public double MomentPrice { get; init; }
        public ReceptStatus Status { get; init; }
        public DateTimeOffset Date { get; init; }
        public bool IsDeleted { get; init; }
        public Guid? PartnerId { get; init; }
    }
}
