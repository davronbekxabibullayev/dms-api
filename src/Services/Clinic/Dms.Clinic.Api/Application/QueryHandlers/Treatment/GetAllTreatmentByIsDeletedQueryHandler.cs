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
    public sealed record GetAllTreatmentByIsDeletedQueryHandler : IQueryHandler<GetAllTreatmentByIsDeletedQuery, IEnumerable<TreatmentModel>>
    {
        private readonly IDbContext _clinicDbContext;
        private readonly IMapper _mapper;
        public GetAllTreatmentByIsDeletedQueryHandler(IDbContext clinicDbContext, IMapper mapper)
        {
            _clinicDbContext = clinicDbContext;
            _mapper = mapper;
        }
        public async Task<IEnumerable<TreatmentModel>> Handle(GetAllTreatmentByIsDeletedQuery request, CancellationToken cancellationToken)
        {
            var deletedTreatments = await _clinicDbContext.Treatments.Where(a => a.IsDeleted == request.IsDeleted)
                .ProjectTo<TreatmentModel>(_mapper.ConfigurationProvider).ToListAsync(cancellationToken);

            if (deletedTreatments.Count == 0)
            {
                throw new NotFoundException();
            }

            return deletedTreatments;
        }
    }
}
