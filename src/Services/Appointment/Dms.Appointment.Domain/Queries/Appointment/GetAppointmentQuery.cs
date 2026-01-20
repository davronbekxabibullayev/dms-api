using Dms.Appointment.Contracts.Models;
using Dms.Common.Abstractions.Mediator;

namespace Dms.Appointment.Domain.Queries.Appointment
{
    public sealed record GetAppointmentQuery(Guid AppointmentId) : IQuery<AppointmentModel>;
}
