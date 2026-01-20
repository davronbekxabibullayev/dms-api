using AutoMapper;
using AutoMapper.QueryableExtensions;
using Dms.Clinic.Contracts.Models;
using Dms.Clinic.Domain.Queries.Clinic;
using Dms.Clinic.Infrastructure.Persistance;
using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Dms.Clinic.Api.Application.QueryHandlers.Clinic
{
    public sealed record GetByNameClinicQueryHandler : IQueryHandler<GetByNameClinicQuery, IEnumerable<ClinicModel>>
    {
        private readonly IDbContext _clinicDbContext;
        private readonly IMapper _mapper;

        public GetByNameClinicQueryHandler(IDbContext clinicDbContext, IMapper mapper)
        {
            _clinicDbContext = clinicDbContext;
            _mapper = mapper;
        }
        public async Task<IEnumerable<ClinicModel>> Handle(GetByNameClinicQuery request, CancellationToken cancellationToken)
        {
            var clinics = await _clinicDbContext.Clinics.Where(a => a.Name.ToLower().
            Contains(request.Name.ToLower())).ProjectTo<ClinicModel>(_mapper.ConfigurationProvider).ToListAsync(cancellationToken);

            if (clinics.Count == 0)
            {
                throw new NotFoundException();
            }

            return clinics;
        }
    }
}
