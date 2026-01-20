using AutoMapper;
using AutoMapper.QueryableExtensions;
using Dms.Common.Abstractions.Mediator;
using Dms.Common.Contracts.Models;
using Dms.Common.Domain.Queries.Country;
using Dms.Common.Infrastructure.Persistance;
using System.Data;

namespace Dms.Common.Api.Application.QueryHandlers.Country
{
    public sealed record GetCountriesQueryHandler : IQueryHandler<GetCountriesQuery, IEnumerable<CountryModel>>
    {
        private readonly IDbContext _dbContext;
        private readonly IMapper _mapper;
        public GetCountriesQueryHandler(IDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }
        public Task<IEnumerable<CountryModel>> Handle(GetCountriesQuery request, CancellationToken cancellationToken)
        {
            var addressList = _dbContext.Countries.ProjectTo<CountryModel>(_mapper.ConfigurationProvider).AsEnumerable();

            return Task.FromResult(addressList);
        }
    }
}
