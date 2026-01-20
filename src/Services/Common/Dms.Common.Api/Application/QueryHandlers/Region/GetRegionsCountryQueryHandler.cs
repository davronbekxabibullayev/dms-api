using Dms.Common.Abstractions.Mediator;
using Dms.Common.Contracts.Models;
using Dms.Common.Domain.Queries.Region;
using Dms.Common.Infrastructure.Persistance;
using Microsoft.EntityFrameworkCore;

namespace Dms.Common.Api.Application.QueryHandlers.Region
{
    public sealed record GetRegionsCountryQueryHandler : IQueryHandler<GetRegionsCountryQuery, IEnumerable<RegionModel>>
    {
        private readonly IDbContext _dbContext;

        public GetRegionsCountryQueryHandler(IDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<IEnumerable<RegionModel>> Handle(GetRegionsCountryQuery request, CancellationToken cancellationToken)
        {
            var regions = await _dbContext.Regions.Where(x => x.CountryId == request.Id).Select(x => new RegionModel
            {
                Id = x.Id,
                Name = x.Name,
                NameKa = x.NameKa,
                NameRu = x.NameRu,
                NameUz = x.NameUz,
                Code = x.Code,
                DigitCode = x.DigitCode,
                CountryId = x.CountryId
            }).ToListAsync();

            return regions;
        }
    }
}
