using AutoMapper;
using AutoMapper.QueryableExtensions;
using Dms.Common.Abstractions.Mediator;
using Dms.Common.Contracts.Models;
using Dms.Common.Domain.Queries.Profession;
using Dms.Common.Infrastructure.Persistance;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace Dms.Common.Api.Application.QueryHandlers.Profession
{
    public sealed record SearchProfessionsQueryHandler : IQueryHandler<SearchProfessionsQuery, IEnumerable<ProfessionModel>>
    {
        private readonly IDbContext _dbContext;
        private readonly IMapper _mapper;

        public SearchProfessionsQueryHandler(IDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ProfessionModel>> Handle(SearchProfessionsQuery request, CancellationToken cancellationToken)
        {
            var name = request.Name.Trim().ToLower();

            return await _dbContext.Professions
                .Where(x => x.Name.ToLower().StartsWith(name) ||
                            x.NameUz.ToLower().StartsWith(name) ||
                            x.NameRu.ToLower().StartsWith(name) ||
                            x.NameKa.ToLower().StartsWith(name)).ProjectTo<ProfessionModel>(_mapper.ConfigurationProvider)
                .ToListAsync(cancellationToken);
        }
    }
}


