using AutoMapper;
using Dms.Common.Abstractions.Mediator;
using Dms.Common.Contracts.Models;
using Dms.Common.Domain.Queries.City;
using Dms.Common.Infrastructure.Persistance;
using Dms.Core.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Dms.Common.Api.Application.QueryHandlers.City
{
    public sealed record GetCityQueryHandler : IQueryHandler<GetCityQuery, CityModel>
    {
        private readonly IDbContext _dbContext;
        private readonly IMapper _mapper;

        public GetCityQueryHandler(IDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }

        public async Task<CityModel> Handle(GetCityQuery query, CancellationToken cancellationToken)
        {
            var entity = await _dbContext.Cities.FirstOrDefaultAsync(x => x.Id == query.Id, cancellationToken) ?? throw new NotFoundException();

            return _mapper.Map<CityModel>(entity);
        }
    }
}
