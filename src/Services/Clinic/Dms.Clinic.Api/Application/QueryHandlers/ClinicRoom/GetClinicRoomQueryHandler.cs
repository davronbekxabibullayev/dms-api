using AutoMapper;
using Dms.Clinic.Contracts.Models;
using Dms.Clinic.Domain.Queries.Clinic;
using Dms.Clinic.Domain.Queries.ClinicRoom;
using Dms.Clinic.Infrastructure.Persistance;
using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Dms.Clinic.Api.Application.QueryHandlers.ClinicRoom
{
    public sealed record GetClinicRoomQueryHandler : IQueryHandler<GetClinicRoomQuery, ClinicRoomModel>
    {
        private readonly IDbContext _context;
        private readonly IMapper _mapper;
        public GetClinicRoomQueryHandler(IDbContext context,IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        async Task<ClinicRoomModel> IRequestHandler<GetClinicRoomQuery, ClinicRoomModel>.Handle(GetClinicRoomQuery request, CancellationToken cancellationToken)
        {
            var clinicRoom = await _context.ClinicRooms.FirstOrDefaultAsync(x=>x.Id == request.Id);

            if (clinicRoom == null)
            {
                throw new NotFoundException();
            }

            return _mapper.Map<ClinicRoomModel>(clinicRoom);
        }
    }
}
