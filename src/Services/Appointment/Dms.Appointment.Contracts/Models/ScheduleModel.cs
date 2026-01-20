namespace Dms.Appointment.Contracts.Models
{
    public record ScheduleModel(Guid Id,
        DateTimeOffset From,
        DateTimeOffset To,
        int Duration,
        Guid OwnerId,
        bool IsActive
    );
}
