using AutoMapper;
using AutoMapper.QueryableExtensions;
using Dms.Clinic.Contracts.Models;
using Dms.Clinic.Domain.Queries.Treatment;
using Dms.Clinic.Infrastructure.Persistance;
using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Dms.Clinic.Api.Application.QueryHandlers.Treatment
{
    public sealed record GetAllTreatmentByStatusQueryHandler : IQueryHandler<GetAllTreatmentByStatusQuery, IEnumerable<TreatmentModel>>
    {
        private readonly IDbContext _clinicDbContext;
        private readonly IMapper _mapper;
        public GetAllTreatmentByStatusQueryHandler(IDbContext clinicDbContext, IMapper mapper)
        {
            _clinicDbContext = clinicDbContext;
            _mapper = mapper;
        }
        public async Task<IEnumerable<TreatmentModel>> Handle(GetAllTreatmentByStatusQuery request, CancellationToken cancellationToken)
        {
            var treatments = await _clinicDbContext.Treatments.Where(a => a.Status == request.Status)
                                .ProjectTo<TreatmentModel>(_mapper.ConfigurationProvider).ToListAsync(cancellationToken);

            if (treatments.Count == 0)
            {
                throw new NotFoundException();
            }

            return treatments;

        }
    }
}
