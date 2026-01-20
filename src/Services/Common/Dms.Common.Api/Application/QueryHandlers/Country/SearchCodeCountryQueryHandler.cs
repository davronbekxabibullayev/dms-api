using AutoMapper;
using Dms.Common.Abstractions.Mediator;
using Dms.Common.Contracts.Models;
using Dms.Common.Domain.Queries.Country;
using Dms.Common.Infrastructure.Persistance;
using Dms.Core.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Dms.Common.Api.Application.QueryHandlers.Country
{
    public sealed record SearchCodeCountryQueryHandler : IQueryHandler<SearchCodeCountryQuery, CountryModel>
    {
        private readonly IDbContext _dbContext;
        private readonly IMapper _mapper;

        public SearchCodeCountryQueryHandler(IDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }
        public async Task<CountryModel> Handle(SearchCodeCountryQuery request, CancellationToken cancellationToken)
        {
            var country = await _dbContext.Countries.FirstOrDefaultAsync(f => f.Code == request.Code, cancellationToken) ?? throw new NotFoundException();

            return _mapper.Map<CountryModel>(country);
        }
    }
}
