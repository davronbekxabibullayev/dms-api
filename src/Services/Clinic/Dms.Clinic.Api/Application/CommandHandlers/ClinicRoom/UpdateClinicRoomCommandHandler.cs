using Dms.Clinic.Domain.Commands.ClinicRoom;
using Dms.Clinic.Infrastructure.Persistance;
using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Dms.Clinic.Api.Application.CommandHandlers.ClinicRoom
{
    public sealed record UpdateClinicRoomCommandHandler : ICommandHandler<UpdateClinicRoomCommand, Guid>
    {
        private readonly IDbContext _context;

        public UpdateClinicRoomCommandHandler(IDbContext context)
        {
            _context = context;
        }

        public async Task<Guid> Handle(UpdateClinicRoomCommand request, CancellationToken cancellationToken)
        {
            var clinicRoom = await _context.ClinicRooms.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

            if (clinicRoom == null) { throw new NotFoundException(); }

            clinicRoom.Id = request.Id;
            clinicRoom.Code = request.Code;
            clinicRoom.Name = request.Name;
            clinicRoom.NameRu = request.NameRu;
            clinicRoom.NameKa = request.NameKa;
            clinicRoom.NameUz = request.NameUz;

            _context.ClinicRooms.Update(clinicRoom);
            await _context.SaveChangesAsync(cancellationToken);

            return clinicRoom.Id;
        }
    }
}
