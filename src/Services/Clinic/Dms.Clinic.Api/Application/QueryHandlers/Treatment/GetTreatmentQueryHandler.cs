using AutoMapper;
using Dms.Clinic.Contracts.Models;
using Dms.Clinic.Domain.Queries.Treatment;
using Dms.Clinic.Infrastructure.Persistance;
using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Dms.Clinic.Api.Application.QueryHandlers.Treatment
{
    public sealed record GetTreatmentQueryHandler : IQueryHandler<GetTreatmentQuery, TreatmentModel>
    {
        private readonly IDbContext _clinicDbContext;
        private readonly IMapper _mapper;

        public GetTreatmentQueryHandler(IDbContext clinicDbContext, IMapper mapper)
        {
            _clinicDbContext = clinicDbContext;
            _mapper = mapper;
        }
        public async Task<TreatmentModel> Handle(GetTreatmentQuery request, CancellationToken cancellationToken)
        {
            var treatment = await _clinicDbContext.Treatments.FirstOrDefaultAsync(a => a.Id == request.Id, cancellationToken);

            if (treatment == null)
            {
                throw new NotFoundException();
            }

            var treatmentModel = _mapper.Map<TreatmentModel>(treatment);

            return treatmentModel;
        }
    }
}
