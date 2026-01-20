using AutoMapper;
using AutoMapper.QueryableExtensions;
using Dms.Common.Abstractions.Mediator;
using Dms.Common.Contracts.Models;
using Dms.Common.Domain.Queries.Profession;
using Dms.Common.Infrastructure.Persistance;
using Microsoft.EntityFrameworkCore;

namespace Dms.Common.Api.Application.QueryHandlers.Profession
{
    public sealed record SearchCodeProfessionsQueryHandler : IQueryHandler<SearchCodeProfessionsQuery, IEnumerable<ProfessionModel>>
    {
        private readonly IDbContext _dbContext;
        private readonly IMapper _mapper;

        public SearchCodeProfessionsQueryHandler(IDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ProfessionModel>> Handle(SearchCodeProfessionsQuery request, CancellationToken cancellationToken)
        {
            return await _dbContext.Professions
                .Where(x => request.Codes.Contains(x.Code))
                        .ProjectTo<ProfessionModel>(_mapper.ConfigurationProvider)
                .ToListAsync(cancellationToken);
        }
    }
}
