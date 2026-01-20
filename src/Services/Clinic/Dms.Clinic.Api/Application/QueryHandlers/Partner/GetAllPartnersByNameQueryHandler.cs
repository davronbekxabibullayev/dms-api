using AutoMapper;
using AutoMapper.QueryableExtensions;
using Dms.Clinic.Contracts.Models;
using Dms.Clinic.Domain.Queries.Partner;
using Dms.Clinic.Infrastructure.Persistance;
using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Dms.Clinic.Api.Application.QueryHandlers.Partner
{
    public sealed record GetAllPartnersByNameQueryHandler : IQueryHandler<GetAllPartnersByNameQuery, IEnumerable<PartnerModel>>
    {
        private readonly IDbContext _clinicDbContext;
        private readonly IMapper _mapper;

        public GetAllPartnersByNameQueryHandler(IDbContext clinicDbContext, IMapper mapper)
        {
            _clinicDbContext = clinicDbContext;
            _mapper = mapper;
        }
        public async Task<IEnumerable<PartnerModel>> Handle(GetAllPartnersByNameQuery request, CancellationToken cancellationToken)
        {
            var partners = await _clinicDbContext.Partners.Where(a => a.FullName.ToLower()
            .Contains(request.Name.ToLower())).ProjectTo<PartnerModel>(_mapper.ConfigurationProvider).ToListAsync(cancellationToken);

            if (partners.Count == 0)
            {
                throw new NotFoundException();
            }

            return partners;
        }
    }
}
