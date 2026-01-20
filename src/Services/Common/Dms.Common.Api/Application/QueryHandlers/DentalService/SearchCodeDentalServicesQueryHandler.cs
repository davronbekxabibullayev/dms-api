using AutoMapper;
using AutoMapper.QueryableExtensions;
using Dms.Common.Abstractions.Mediator;
using Dms.Common.Contracts.Models;
using Dms.Common.Domain.Queries.DentalService;
using Dms.Common.Infrastructure.Persistance;
using Microsoft.EntityFrameworkCore;

namespace Dms.Common.Api.Application.QueryHandlers.DentalService
{
    public sealed record SearchCodeDentalServicesQueryHandler : IQueryHandler<SearchCodeDentalServicesQuery, IEnumerable<DentalServiceModel>>
    {
        private readonly IDbContext _dbContext;
        private readonly IMapper _mapper;

        public SearchCodeDentalServicesQueryHandler(IDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }

        public async Task<IEnumerable<DentalServiceModel>> Handle(SearchCodeDentalServicesQuery request, CancellationToken cancellationToken)
        {
            return await _dbContext.DentalServices
                .Where(x => request.Codes.Contains(x.Code))
                        .ProjectTo<DentalServiceModel>(_mapper.ConfigurationProvider)
                .ToListAsync(cancellationToken);
        }
    }
}
