using AutoMapper;
using Dms.Common.Abstractions.Mediator;
using Dms.Common.Contracts.Models;
using Dms.Common.Domain.Queries.City;
using Dms.Common.Infrastructure.Persistance;
using Dms.Core.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Dms.Common.Api.Application.QueryHandlers.City
{
    public sealed record SearchCodeCityQueryHandler : IQueryHandler<SearchCodeCityQuery, CityModel>
    {
        private readonly IDbContext _dbContext;
        private readonly IMapper _mapper;

        public SearchCodeCityQueryHandler(IDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }

        public async Task<CityModel> Handle(SearchCodeCityQuery request, CancellationToken cancellationToken)
        {
            var city = await _dbContext.Cities.FirstOrDefaultAsync(x => x.Code == request.Code, cancellationToken) ?? throw new NotFoundException();

            return _mapper.Map<CityModel>(city);
        }
    }
}
