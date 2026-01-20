using AutoMapper;
using Dms.Clinic.Contracts.Models;
using Dms.Clinic.Domain.Queries.Clinic;
using Dms.Clinic.Infrastructure.Persistance;
using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Dms.Clinic.Api.Application.QueryHandlers.Clinic
{
    public sealed record GetClinicQueryHandler : IQueryHandler<GetClinicQuery, ClinicModel>
    {
        private readonly IDbContext _clinicDbContext;
        private readonly IMapper _mapper;
        public GetClinicQueryHandler(IDbContext clinicDbContext, IMapper mapper)
        {
            _clinicDbContext = clinicDbContext;
            _mapper = mapper;
        }
        public async Task<ClinicModel> Handle(GetClinicQuery request, CancellationToken cancellationToken)
        {
            var clinic = await _clinicDbContext.Clinics.FirstOrDefaultAsync(a => a.Id == request.Id, cancellationToken);
            if (clinic == null)
            {
                throw new NotFoundException();
            }

            var clinic1 = _mapper.Map<ClinicModel>(clinic);

            return clinic1;
        }
    }
}
