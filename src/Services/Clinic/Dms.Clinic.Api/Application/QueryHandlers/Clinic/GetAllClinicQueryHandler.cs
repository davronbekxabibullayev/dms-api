using AutoMapper;
using AutoMapper.QueryableExtensions;
using Dms.Clinic.Contracts.Models;
using Dms.Clinic.Domain.Queries.Clinic;
using Dms.Clinic.Infrastructure.Persistance;
using Dms.Common.Abstractions.Mediator;
using Microsoft.EntityFrameworkCore;

namespace Dms.Clinic.Api.Application.QueryHandlers.Clinic
{
    public sealed record GetAllClinicQueryHandler : IQueryHandler<GetAllClinicQuery, IEnumerable<ClinicModel>>
    {
        private readonly IDbContext _clinicDbContext;
        private readonly IMapper _mapper;

        public GetAllClinicQueryHandler(IDbContext clinicDbContext, IMapper mapper)
        {
            _clinicDbContext = clinicDbContext;
            _mapper = mapper;
        }
        public async Task<IEnumerable<ClinicModel>> Handle(GetAllClinicQuery request, CancellationToken cancellationToken)
        {
            var clinics = await _clinicDbContext.Clinics.ProjectTo<ClinicModel>(_mapper.ConfigurationProvider).ToListAsync(cancellationToken);

            if (clinics.Count == 0)
            {
                throw new DirectoryNotFoundException();
            }

            return clinics;
        }
    }
}
