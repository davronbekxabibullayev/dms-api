using AutoMapper;
using AutoMapper.QueryableExtensions;
using Dms.Common.Abstractions.Mediator;
using Dms.Common.Contracts.Models;
using Dms.Common.Infrastructure.Persistance;
using Microsoft.EntityFrameworkCore;

namespace Dms.Common.Api.Application.QueryHandlers.Specialization
{
    public sealed record SearchSpecializationsQueryHandler : IQueryHandler<SearchSpecializationQuery, IEnumerable<SpecializationModel>>
    {
        private readonly IDbContext _dbContext;
        private readonly IMapper _mapper;
        public async Task<IEnumerable<SpecializationModel>> Handle(SearchSpecializationQuery request, CancellationToken cancellationToken)
        {
            var name = request.Name.ToLower().Trim();

            return await _dbContext.Specializations
                .Where(x => x.Name.ToLower().StartsWith(name) ||
                            x.NameUz.ToLower().StartsWith(name) ||
                            x.NameKa.ToLower().StartsWith(name) ||
                            x.NameRu.ToLower().StartsWith(name))
                .ProjectTo<SpecializationModel>(_mapper.ConfigurationProvider)
            .ToListAsync(cancellationToken);
        }
    }
}
