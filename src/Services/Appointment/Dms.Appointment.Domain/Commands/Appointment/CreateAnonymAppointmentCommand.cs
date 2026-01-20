using Dms.Common.Abstractions.Mediator;
using Dms.Common.Enums;

namespace Dms.Appointment.Domain.Commands.Appointment
{
    public sealed record CreateAnonymAppointmentCommand(DateTimeOffset Date,
       Guid AttandanceId,
       string FirstName,
       string LastName,
       string MiddleName,
       DateTimeOffset BirthDate,
       Gender Gender,
       string Details,
       string PhoneNumber,
       string Email) : ICommand<Guid>;
}
