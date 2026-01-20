using AutoMapper;
using Dms.Appointment.Domain.Commands.Appointment;
using Dms.Appointment.Infrastructure.Persistance;
using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Dms.Appointment.Api.Application.CommandHandlers.Appointment
{
    public sealed record CreateAnonymAppointmentCommandHandler : ICommandHandler<CreateAnonymAppointmentCommand, Guid>
    {
        private readonly IDbContext _appointmentContext;
        private readonly IMapper _mapper;

        public CreateAnonymAppointmentCommandHandler(IDbContext appointmentContext, IMapper mapper)
        {
            _appointmentContext = appointmentContext;
            _mapper = mapper;
        }
        public async Task<Guid> Handle(CreateAnonymAppointmentCommand request, CancellationToken cancellationToken)
        {
            var scheduleOfOwner = await _appointmentContext.Schedules
                                               .FirstOrDefaultAsync(x => x.OwnerId == request.AttandanceId, cancellationToken);
            if (scheduleOfOwner == null)
            {
                throw new NotFoundException("Schedule is not found!");
            }

            var endDate = request.Date.AddMinutes(scheduleOfOwner.Duration);

            var appointment = await _appointmentContext.Appointments
            .FirstOrDefaultAsync(x => x.StartDate <= request.Date
                                        && x.EndDate <= endDate
                                        && x.PhoneNumber == request.PhoneNumber
                                        && x.FullName == $"{request.FirstName} {request.LastName} {request.MiddleName}"
                                        && x.BirthDate == request.BirthDate
                                        && x.AttandanceId == request.AttandanceId);

            var appointments = _appointmentContext.Appointments.Where(x => x.AttandanceId == request.AttandanceId);

            if (request.Date >= endDate)
            {
                throw new ApplicationException("The EndTime must be greater than the StartDate!");
            }

            var isExistAppointment = await appointments.AnyAsync(x =>
                  x.StartDate <= request.Date && x.EndDate >= request.Date
                  || endDate >= x.StartDate && endDate <= x.EndDate
                  || endDate >= x.EndDate && request.Date <= x.StartDate
                  , cancellationToken);

            if (isExistAppointment || appointment != null)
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

            //if (schedule == null)
            //{
            //    throw new NotFoundException("Attandance's Schedule is not found!");
            //}

            //var restrictions  //= schedule.ScheduleRestrictions.Where(x => x.IsActive == true).ToList();

            //if (restrictions != null)
            //{
            //    for (int i = 0; i < restrictions.Count(); i++)
            //    {
            //        if (restrictions[i].From <= request.Date && restrictions[i].To >= request.Date
            //            || endDate >= restrictions[i].From && endDate <= restrictions[i].To
            //            || endDate >= restrictions[i].To && request.Date <= restrictions[i].From)
            //        {
            //            throw new ApplicationException("There has restriction at this time!");
            //        }
            //    }
            //}

            //var scheduleOptions = schedule.ScheduleOptions.ToList();

            //if (scheduleOptions.Any(x => x.WeekDay == request.Date.DayOfWeek) == false
            //   || scheduleOptions.Any(x => x.WeekDay == endDate.DayOfWeek) == false)
            //{
            //    throw new ApplicationException("The time you choose don't match weekday of work!");
            //}

            //var scheduleOption = scheduleOptions.FirstOrDefault(x => x.WeekDay == request.Date.DayOfWeek);

            //if ((request.Date.TimeOfDay >= scheduleOption.BeginTime
            //   && endDate.TimeOfDay <= scheduleOption.EndTime) == false)
            //{
            //    throw new ApplicationException("The time you choose don't match time of work!");
            //}

            appointment = _mapper.Map(request, appointment);
            appointment.FullName = $"{request.FirstName} {request.LastName} {request.MiddleName}";

            await _appointmentContext.Appointments.AddAsync(appointment, cancellationToken);
            await _appointmentContext.SaveChangesAsync(cancellationToken);

            return appointment.Id;
        }
    }
}
