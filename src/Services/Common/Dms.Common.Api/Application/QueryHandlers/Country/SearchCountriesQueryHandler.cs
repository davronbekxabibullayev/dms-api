using AutoMapper;
using AutoMapper.QueryableExtensions;
using Dms.Common.Abstractions.Mediator;
using Dms.Common.Contracts.Models;
using Dms.Common.Domain.Queries.Country;
using Dms.Common.Infrastructure.Persistance;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace Dms.Common.Api.Application.QueryHandlers.Country
{
    public sealed record SearchCountriesQueryHandler : IQueryHandler<SearchCountriesQuery, IEnumerable<CountryModel>>
    {
        private readonly IDbContext _dbContext;
        private readonly IMapper _mapper;

        public SearchCountriesQueryHandler(IDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }

        public async Task<IEnumerable<CountryModel>> Handle(SearchCountriesQuery request, CancellationToken cancellationToken)
        {
            var name = request.Name.Trim().ToLower();

            return await _dbContext.Countries
                .Where(x => x.Name.ToLower().StartsWith(name) ||
                            x.NameUz.ToLower().StartsWith(name) ||
                            x.NameRu.ToLower().StartsWith(name) ||
                            x.NameKa.ToLower().StartsWith(name)).ProjectTo<CountryModel>(_mapper.ConfigurationProvider)
                .ToListAsync(cancellationToken);
        }
    }
}


