using Dms.Common.Enums;

namespace Dms.Appointment.Contracts.Models
{
    public record AppointmentModel(Guid Id,
         DateTimeOffset StartDate,
         DateTimeOffset EndDate,
         string FirstName,
         string LastName,
         string MiddleName,
         DateTimeOffset BirthDate,
         Gender Gender,
         Guid AttandanceId,
         string Details,
         string PhoneNumber,
         string Email);
}
