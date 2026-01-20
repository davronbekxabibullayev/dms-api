using Dms.Clinic.Domain.Commands.ClinicRoom;
using Dms.Clinic.Infrastructure.Persistance;
using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Dms.Clinic.Api.Application.CommandHandlers.ClinicRoom
{
    public sealed record DeleteClinicRoomCommandHandler : ICommandHandler<DeleteClinicRoomCommand, bool>
    {
        private readonly IDbContext _context;

        public DeleteClinicRoomCommandHandler(IDbContext context)
        {
            _context = context;
        }

        public async Task<bool> Handle(DeleteClinicRoomCommand request, CancellationToken cancellationToken)
        {
            var clinicRoom = await _context.ClinicRooms.FirstOrDefaultAsync(x => x.Id == request.Id,cancellationToken);

            if(clinicRoom == null)
            {
                throw new NotFoundException();
            }
            
            _context.ClinicRooms.Remove(clinicRoom);
            return await _context.SaveChangesAsync(cancellationToken)>0;
        }
    }
}
