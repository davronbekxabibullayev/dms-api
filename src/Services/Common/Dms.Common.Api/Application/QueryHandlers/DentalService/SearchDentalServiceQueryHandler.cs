using AutoMapper;
using AutoMapper.QueryableExtensions;
using Dms.Common.Abstractions.Mediator;
using Dms.Common.Contracts.Models;
using Dms.Common.Domain.Queries.DentalService;
using Dms.Common.Infrastructure.Persistance;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace Dms.Common.Api.Application.QueryHandlers.City
{
    public sealed record SearchDentalServicesQueryHandler : IQueryHandler<SearchDentalServicesQuery, IEnumerable<DentalServiceModel>>
    {
        private readonly IDbContext _dbContext;
        private readonly IMapper _mapper;

        public SearchDentalServicesQueryHandler(IDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }

        public async Task<IEnumerable<DentalServiceModel>> Handle(SearchDentalServicesQuery request, CancellationToken cancellationToken)
        {
            var name = request.Name.Trim().ToLower();

            return await _dbContext.DentalServices
                .Where(x => x.Name.ToLower().StartsWith(name) ||
                            x.NameUz.ToLower().StartsWith(name) ||
                            x.NameRu.ToLower().StartsWith(name) ||
                            x.NameKa.ToLower().StartsWith(name)).ProjectTo<DentalServiceModel>(_mapper.ConfigurationProvider)
                .ToListAsync(cancellationToken);
        }
    }
}


