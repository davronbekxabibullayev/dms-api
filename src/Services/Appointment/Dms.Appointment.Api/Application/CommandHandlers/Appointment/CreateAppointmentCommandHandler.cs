using Dms.Appointment.Domain.Commands.Appointment;
using Dms.Appointment.Infrastructure.Persistance;
using Dms.Clinic.Client;
using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Dms.Appointment.Api.Application.CommandHandlers.Appointment
{
    public sealed record CreateAppointmentCommandHandler : ICommandHandler<CreateAppointmentCommand, Guid>
    {
        private readonly IDbContext _appointmentContext;
        private readonly IClinicClient _client;

        public CreateAppointmentCommandHandler(IDbContext appointmentContext, IClinicClient client)
        {
            _appointmentContext = appointmentContext;
            _client = client;
        }
        public async Task<Guid> Handle(CreateAppointmentCommand request, CancellationToken cancellationToken)
        {
            var scheduleOfOwner = await _appointmentContext.Schedules
                                               .FirstOrDefaultAsync(x => x.OwnerId == request.AttandanceId, cancellationToken);

            if (scheduleOfOwner == null)
            {
                throw new NotFoundException("Schedule is not found!");
            }

            var endDate = request.Date.AddMinutes(scheduleOfOwner.Duration);

            var appointmentForPatient = await _appointmentContext.Appointments
            .FirstOrDefaultAsync(x => x.AppointantId == request.AppointantId
                                      && x.StartDate == request.Date
                                      && x.EndDate == endDate, cancellationToken);

            var appointments = _appointmentContext.Appointments.Where(x => x.AttandanceId == request.AttandanceId);

            var isExistAppointment = await appointments.AnyAsync(x =>
                x.StartDate <= request.Date && x.EndDate >= request.Date
                  || endDate >= x.StartDate && endDate <= x.EndDate
                  || endDate >= x.EndDate && request.Date <= x.StartDate
                  , cancellationToken);

            if (isExistAppointment || appointmentForPatient != null)
            {
                throw new AlreadyExistException("Appointment");
            }

            if (request.Date < DateTime.Now)
            {
                throw new ApplicationException("The time you choose must not be less than the current time");
            }

            var schedule = await _appointmentContext.Schedules
                                         .Include(x => x.ScheduleOptions)
                                         .Include(x => x.ScheduleRestrictions)
                                         .FirstOrDefaultAsync(x => x.OwnerId == request.AttandanceId && x.IsActive == true, cancellationToken);

            var restrictions = schedule.ScheduleRestrictions.Where(x=>x.Id == x.Id).ToList();// IsActive == true).ToList();

            if (restrictions != null)
            {
                for (int i = 0; i < restrictions.Count(); i++)
                {
                    if (restrictions[i].From <= request.Date && restrictions[i].To >= request.Date
                        || endDate >= restrictions[i].From && endDate <= restrictions[i].To
                        || endDate >= restrictions[i].To && request.Date <= restrictions[i].From)
                    {
                        throw new ApplicationException("There has restriction at this time!");
                    }
                }
            }

            var scheduleOptions = schedule.ScheduleOptions.ToList();

            //if (!scheduleOptions.Any(x => x.WeekDay == request.Date.DayOfWeek))
            //{
            //    throw new ApplicationException("The time you choose don't match weekday of work!");
            //}

            var scheduleOption = scheduleOptions.FirstOrDefault(x=>x.Id == request.AppointantId);

            if (!(request.Date.TimeOfDay >= scheduleOption.BeginTime
               && endDate.TimeOfDay <= scheduleOption.EndTime))
            {
                throw new ApplicationException("The time you choose don't match time of work!");
            }

            var patientModel = await _client.GetPatientAsync(request.AppointantId);

            var appoinment = new Domain.Entities.Appointment()
            {
                StartDate = request.Date,
                EndDate = endDate,
                AttandanceId = request.AttandanceId,
                AppointantId = request.AppointantId,
                BirthDate = patientModel.BirthDate,
                FirstName = patientModel.FirstName,
                LastName = patientModel.LastName,
                MiddleName = patientModel.MiddleName,
                FullName = $"{patientModel.FirstName} {patientModel.LastName} {patientModel.MiddleName}",
                Email = patientModel.Email ?? "",
                PhoneNumber = patientModel.PhoneNumber,
                Gender = patientModel.Gender
            };

            await _appointmentContext.Appointments.AddAsync(appoinment, cancellationToken);
            await _appointmentContext.SaveChangesAsync(cancellationToken);

            return appoinment.Id;
        }
    }
}
