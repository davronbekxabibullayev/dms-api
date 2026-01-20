using Dms.Clinic.Domain.Commands.ClinicRoom;
using Dms.Clinic.Infrastructure.Persistance;
using Dms.Common.Abstractions.Mediator;
using Dms.Common.Models;
using Dms.Core.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Dms.Clinic.Api.Application.CommandHandlers.ClinicRoom
{
    public sealed record DeleteClinicRoomsCommandHandler : ICommandHandler<DeleteClinicRoomsCommand, ApiResult<bool>>
    {
        private readonly IDbContext _context;

        public DeleteClinicRoomsCommandHandler(IDbContext context)
        {
            _context = context;
        }
        
        public async Task<ApiResult<bool>> Handle(DeleteClinicRoomsCommand request, CancellationToken cancellationToken)
        {

            var clinicRooms = await _context.ClinicRooms.AsNoTracking().Where(x => request.Ids.Contains(x.Id)).ToListAsync();

            if (clinicRooms == null)
            {
                throw new NotFoundException();
            }

            _context.ClinicRooms.RemoveRange(clinicRooms);
            var result =  await _context.SaveChangesAsync(cancellationToken);

            return new ApiResult<bool>(result > 0, "Success");
        }
    }
}
