using AutoMapper;
using AutoMapper.QueryableExtensions;
using Dms.Common.Abstractions.Mediator;
using Dms.Common.Contracts.Models;
using Dms.Common.Domain.Queries.Country;
using Dms.Common.Infrastructure.Persistance;
using Microsoft.EntityFrameworkCore;

namespace Dms.Common.Api.Application.QueryHandlers.Country
{
    public sealed record SearchCodeCountriesQueryHandler : IQueryHandler<SearchCodeCountriesQuery, IEnumerable<CountryModel>>
    {
        private readonly IDbContext _dbContext;
        private readonly IMapper _mapper;

        public SearchCodeCountriesQueryHandler(IDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }

        public async Task<IEnumerable<CountryModel>> Handle(SearchCodeCountriesQuery request, CancellationToken cancellationToken)
        {
            return await _dbContext.Countries
                .Where(x => request.Codes.Contains(x.Code))
                        .ProjectTo<CountryModel>(_mapper.ConfigurationProvider)
                .ToListAsync(cancellationToken);
        }
    }
}
