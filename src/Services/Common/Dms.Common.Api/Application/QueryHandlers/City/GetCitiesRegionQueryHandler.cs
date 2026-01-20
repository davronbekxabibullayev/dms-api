using Dms.Common.Abstractions.Mediator;
using Dms.Common.Contracts.Models;
using Dms.Common.Domain.Queries.City;
using Dms.Common.Infrastructure.Persistance;
using Microsoft.EntityFrameworkCore;

namespace Dms.Common.Api.Application.QueryHandlers.City
{
    public sealed record GetCitiesRegionQueryHandler : IQueryHandler<GetCitiesRegionQuery, IEnumerable<CityModel>>
    {

        private readonly IDbContext _dbContext;

        public GetCitiesRegionQueryHandler(IDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<CityModel>> Handle(GetCitiesRegionQuery request, CancellationToken cancellationToken)
        {
            var cities = await _dbContext.Cities.Where(x => x.RegionId == request.Id).Select(x => new CityModel
            {
                Id = x.Id,
                Name = x.Name,
                NameKa = x.NameKa,
                NameRu = x.NameRu,
                NameUz = x.NameUz,
                Code = x.Code,
                DigitCode = x.DigitCode
            }).ToListAsync();

            return cities;
        }
    }
}
