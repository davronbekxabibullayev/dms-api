using AutoMapper;
using AutoMapper.QueryableExtensions;
using Dms.Clinic.Contracts.Models;
using Dms.Clinic.Domain.Queries.ClinicRoom;
using Dms.Clinic.Infrastructure.Persistance;
using Dms.Common.Abstractions.Mediator;
using Microsoft.EntityFrameworkCore;

namespace Dms.Clinic.Api.Application.QueryHandlers.ClinicRoom
{
    public sealed record GetAllClinicRoomQueryHandler : IQueryHandler<GetAllClinicRoomsQuery, IEnumerable<ClinicRoomModel>>
    {
        private readonly IDbContext _dbContext;
        private readonly IMapper _mapper;

        public GetAllClinicRoomQueryHandler(IDbContext dbContext,IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;

        }
        public async Task<IEnumerable<ClinicRoomModel>> Handle(GetAllClinicRoomsQuery request, CancellationToken cancellationToken)
        {
            var clinicRooms = await _dbContext.ClinicRooms.ProjectTo<ClinicRoomModel>(_mapper.ConfigurationProvider)
                .ToListAsync(cancellationToken);

            if (clinicRooms.Count == 0)
            {
                throw new DirectoryNotFoundException();
            }

            return clinicRooms;
        }
    }
}
