namespace Dms.Appointment.Contracts.Models
{
    public record ScheduleRestrictionModel(Guid Id,
     DateTimeOffset From,
     DateTimeOffset To,
     Guid ScheduleId,
     bool IsActive
    );
}
