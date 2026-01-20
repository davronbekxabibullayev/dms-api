using Dms.Appointment.Domain.Commands.ScheduleRestriction;
using Dms.Appointment.Infrastructure.Persistance;
using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Dms.Appointment.Api.Application.CommandHandlers.ScheduleRestriction
{
    public sealed record DeleteScheduleRestrictionCommandHandler : ICommandHandler<DeleteScheduleRestrictionCommand, bool>
    {
        private readonly IDbContext _context;

        public DeleteScheduleRestrictionCommandHandler(IDbContext context)
        {
            _context = context;
        }
        public async Task<bool> Handle(DeleteScheduleRestrictionCommand request, CancellationToken cancellationToken)
        {
            var scheduleRestriction = await _context.ScheduleRestrictions
                                                    .FirstOrDefaultAsync(x => x.Id == request.ScheduleRestrictionId, cancellationToken);

            if (scheduleRestriction == null)
            {
                throw new NotFoundException("scheduleRestriction is not found!");
            }

            _context.ScheduleRestrictions.Remove(scheduleRestriction);
            var result = await _context.SaveChangesAsync(cancellationToken);

            return result > 0;
        }
    }
}
