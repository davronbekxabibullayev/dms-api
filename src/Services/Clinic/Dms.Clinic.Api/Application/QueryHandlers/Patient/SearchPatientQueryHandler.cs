using AutoMapper;
using AutoMapper.QueryableExtensions;
using Dms.Clinic.Contracts.Models;
using Dms.Clinic.Domain.Queries.Patient;
using Dms.Clinic.Infrastructure.Persistance;
using Dms.Common.Abstractions.Mediator;
using Microsoft.EntityFrameworkCore;

namespace Dms.Clinic.Api.Application.QueryHandlers.Patient
{
    public sealed record SearchPatientQueryHandler : IQueryHandler<SearchPatientQuery, IEnumerable<PatientModel>>
    {
        private readonly IDbContext _context;
        private readonly IMapper _mapper;
        public SearchPatientQueryHandler(IDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<IEnumerable<PatientModel>> Handle(SearchPatientQuery request, CancellationToken cancellationToken)
        {
            var patient = request.name.ToLower();

            return await _context.Patients
                .Where(x => x.FirstName.ToLower().StartsWith(patient) ||
                           x.MiddleName.ToLower().StartsWith(patient) ||
                           x.LastName.ToLower().StartsWith(patient))
                        .ProjectTo<PatientModel>(_mapper.ConfigurationProvider)
                        .ToListAsync(cancellationToken);
        }
    }
}
