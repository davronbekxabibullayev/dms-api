using AutoMapper;
using AutoMapper.QueryableExtensions;
using Dms.Common.Abstractions.Mediator;
using Dms.Common.Contracts.Models;
using Dms.Common.Domain.Queries.Specialization;
using Dms.Common.Infrastructure.Persistance;
using Microsoft.EntityFrameworkCore;

namespace Dms.Common.Api.Application.QueryHandlers.Specialization
{
    public sealed record SearchCodeSpecializationsQueryHandler : IQueryHandler<SearchCodeSpecializationsQuery, IEnumerable<SpecializationModel>>
    {
        private readonly IDbContext _dbContext;
        private readonly IMapper _mapper;

        public SearchCodeSpecializationsQueryHandler(IDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }

        public async Task<IEnumerable<SpecializationModel>> Handle(SearchCodeSpecializationsQuery request, CancellationToken cancellationToken)
        {
            return await _dbContext.Specializations
                .Where(x => request.Codes.Contains(x.Code))
                        .ProjectTo<SpecializationModel>(_mapper.ConfigurationProvider)
                .ToListAsync(cancellationToken);
        }
    }
}
