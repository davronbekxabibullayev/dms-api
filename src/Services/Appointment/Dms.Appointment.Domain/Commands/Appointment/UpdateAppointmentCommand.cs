using Dms.Common.Abstractions.Mediator;
using Dms.Common.Enums;

namespace Dms.Appointment.Domain.Commands.Appointment
{
    public sealed record UpdateAppointmentCommand(Guid Id,
          DateTimeOffset StartDate,
          DateTimeOffset EndDate,
          string FirstName,
          string LastName,
          string MiddleName,
          DateTimeOffset BirthDate,
          Gender Gender,
          string Details,
          string PhoneNumber,
          string Email) : ICommand<Guid>;
}
