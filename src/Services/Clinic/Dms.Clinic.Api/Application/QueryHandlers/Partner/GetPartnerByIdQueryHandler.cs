using AutoMapper;
using Dms.Clinic.Contracts.Models;
using Dms.Clinic.Domain.Queries.Partner;
using Dms.Clinic.Infrastructure.Persistance;
using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Dms.Clinic.Api.Application.QueryHandlers.Partner
{
    public sealed record GetPartnerByIdQueryHandler : IQueryHandler<GetPartnerByIdQuery, PartnerModel>
    {
        private readonly IDbContext _clinicDbContext;
        private readonly IMapper _mapper;

        public GetPartnerByIdQueryHandler(IDbContext clinicDbContext, IMapper mapper)
        {
            _clinicDbContext = clinicDbContext;
            _mapper = mapper;
        }
        public async Task<PartnerModel> Handle(GetPartnerByIdQuery request, CancellationToken cancellationToken)
        {
            var pertner = _clinicDbContext.Partners.FirstOrDefaultAsync(a => a.Id == request.Id);

            if (pertner == null)
            {
                throw new NotFoundException();
            }

            var partner1 = _mapper.Map<PartnerModel>(pertner);

            return partner1;
        }
    }
}
