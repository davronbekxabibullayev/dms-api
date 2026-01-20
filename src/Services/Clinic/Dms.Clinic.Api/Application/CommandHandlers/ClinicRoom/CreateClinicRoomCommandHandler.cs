using Dms.Clinic.Domain.Commands.ClinicRoom;
using Dms.Clinic.Domain.Entities;
using Dms.Clinic.Infrastructure.Persistance;
using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Dms.Clinic.Api.Application.CommandHandlers.ClinicRoom
{
    public sealed record CreateClinicRoomCommandHandler : ICommandHandler<CreateClinicRoomCommand, Guid>
    {
        private readonly IDbContext _context;
        public CreateClinicRoomCommandHandler(IDbContext context)
        {
            _context = context;
        }
        public async Task<Guid> Handle(CreateClinicRoomCommand request, CancellationToken cancellationToken)
        {
            var clinicRoom = await _context.ClinicRooms.FirstOrDefaultAsync(x => x.Code == request.Code, cancellationToken);
            
            if(clinicRoom != null)
            {
                throw new DublicationException();
            }

            var _clinicRoom = new Domain.Entities.ClinicRoom()
            {
                Name = request.Name,
                NameKa = request.NameKa,
                NameRu = request.NameRu,
                NameUz = request.NameUz,
                Code = request.Code,
            };
            await _context.ClinicRooms.AddAsync(_clinicRoom,cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return _clinicRoom.Id;
        }
    }
}
