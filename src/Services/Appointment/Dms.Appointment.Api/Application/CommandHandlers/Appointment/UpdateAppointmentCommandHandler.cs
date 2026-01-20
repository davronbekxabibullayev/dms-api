using AutoMapper;
using Dms.Appointment.Domain.Commands.Appointment;
using Dms.Appointment.Infrastructure.Persistance;
using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Dms.Appointment.Api.Application.CommandHandlers.Appointment
{
    public sealed record UpdateAppointmentCommandHandler : ICommandHandler<UpdateAppointmentCommand, Guid>
    {
        private readonly IDbContext _appointmentDbContext;
        private readonly IMapper _mapper;

        public UpdateAppointmentCommandHandler(IDbContext appointmentDbContext, IMapper mapper)
        {
            _appointmentDbContext = appointmentDbContext;
            _mapper = mapper;
        }
        public async Task<Guid> Handle(UpdateAppointmentCommand request, CancellationToken cancellationToken)
        {
            if (request.StartDate >= request.EndDate)
            {
                throw new ApplicationException("The EndDate must be greater than the StartDate!");
            }

            var appointment = await _appointmentDbContext.Appointments
                                                         .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

            if (appointment == null)
            {
                throw new NotFoundException("Appointment Is Not Found!");
            }

            if (request.StartDate >= request.EndDate)
            {
                throw new ApplicationException("The EndTime must be greater than the StartDate!");
            }

            var appointments = _appointmentDbContext.Appointments.Where(x => x.AttandanceId == appointment.AttandanceId);

            var isExistAppointment = await appointments.AnyAsync(x =>
                  x.StartDate <= request.StartDate && x.EndDate >= request.StartDate
                  || request.EndDate >= x.StartDate && request.EndDate <= x.EndDate
                  || request.EndDate >= x.EndDate && request.StartDate <= x.StartDate
                  , cancellationToken);

            if (isExistAppointment != null)
            {
                throw new AlreadyExistException("Appointment");
            }

            if (request.StartDate < DateTime.Now)
            {
                throw new ApplicationException("The time you choose must not be less than the current time");
            }

            var schedule = await _appointmentDbContext.Schedules
                                         .Include(x => x.ScheduleOptions)
                                         .Include(x => x.ScheduleRestrictions)
                                         .FirstOrDefaultAsync(x => x.OwnerId == appointment.AttandanceId && x.IsActive == true, cancellationToken);

            var restrictions = schedule.ScheduleRestrictions.Where(x => x.Id == x.Id).ToList();//x.IsActive == true).ToList();

            if (restrictions != null)
            {
                for (int i = 0; i < restrictions.Count(); i++)
                {
                    if (restrictions[i].From <= request.StartDate && restrictions[i].To >= request.StartDate
                        || request.EndDate >= restrictions[i].From && request.EndDate <= restrictions[i].To
                        || request.EndDate >= restrictions[i].To && request.StartDate <= restrictions[i].From)
                    {
                        throw new ApplicationException("There has restriction at this time!");
                    }
                }
            }

            var scheduleOptions = schedule.ScheduleOptions.ToList();

            //if (scheduleOptions.Any(x => x.WeekDay == request.StartDate.DayOfWeek) == false
            //   || scheduleOptions.Any(x => x.WeekDay == request.EndDate.DayOfWeek) == false)
            //{
            //    throw new ApplicationException("The time you choose don't match weekday of work!");
            //}

            var scheduleOption = scheduleOptions.FirstOrDefault(x => x.Id == request.Id);

            if ((request.StartDate.TimeOfDay >= scheduleOption.BeginTime
               && request.EndDate.TimeOfDay <= scheduleOption.EndTime) == false)
            {
                throw new ApplicationException("The time you choose don't match time of work!");
            }

            appointment = _mapper.Map(request, appointment);

            _appointmentDbContext.Appointments.Update(appointment);
            await _appointmentDbContext.SaveChangesAsync(cancellationToken);

            return appointment.Id;
        }
    }
}
