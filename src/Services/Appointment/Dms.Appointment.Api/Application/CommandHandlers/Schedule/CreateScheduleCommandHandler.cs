using AutoMapper;
using Dms.Appointment.Domain.Commands.Schedule;
using Dms.Appointment.Domain.Entities;
using Dms.Appointment.Infrastructure.Persistance;
using Dms.Common.Abstractions.Mediator;
using Microsoft.EntityFrameworkCore;

namespace Dms.Appointment.Api.Application.CommandHandlers.Schedule
{
    public sealed record CreateScheduleCommandHandler : ICommandHandler<CreateScheduleCommand, Guid>
    {
        private readonly IDbContext _appointmentDbContext;
        private readonly IMapper _mapper;

        public CreateScheduleCommandHandler(IDbContext appointmentDbContext, IMapper mapper)
        {
            _appointmentDbContext = appointmentDbContext;
            _mapper = mapper;
        }
        public async Task<Guid> Handle(CreateScheduleCommand command, CancellationToken cancellationToken)
        {
            var schedule = new Domain.Entities.Schedule()
            {
                Duration = command.Request.Duration,
                From = command.Request.From,
                To = command.Request.To,
                IsActive = command.Request.IsActive,
                OwnerId = command.Request.OwnerId,
            };

            if (command.Request.ScheduleOptions != null && command.Request.ScheduleOptions.Count() > 0)
            {
                foreach (var scheduleOption in command.Request.ScheduleOptions)
                {
                    var option = new Domain.Entities.ScheduleOption
                    {
                        BeginTime = scheduleOption.BeginTime,
                        EndTime = scheduleOption.EndTime,
                    };

                    foreach (var dayOfWeekOption in scheduleOption.WeekDays)
                    {
                        option.ScheduleOptionDays.Add(new ScheduleOptionDay
                        {
                            WeekDay = dayOfWeekOption,
                        });
                    }
                    schedule.ScheduleOptions.Add(option);
                }
            }

            if (command.Request.ScheduleRestrictions != null && command.Request.ScheduleRestrictions.Count() > 0)
            {
                foreach (var scheduleRestrictions in command.Request.ScheduleRestrictions)
                {
                    schedule.ScheduleRestrictions.Add(new Domain.Entities.ScheduleRestriction
                    {
                        ScheduleId = schedule.Id,
                        From = scheduleRestrictions.From,
                        To = scheduleRestrictions.To,
                        RestrictionReasonId = scheduleRestrictions.RestrictionReasonId,
                    });
                }
            }

            await _appointmentDbContext.Schedules.AddAsync(schedule, cancellationToken);
            await _appointmentDbContext.SaveChangesAsync(cancellationToken);

            return schedule.Id;
        }
    }
}



