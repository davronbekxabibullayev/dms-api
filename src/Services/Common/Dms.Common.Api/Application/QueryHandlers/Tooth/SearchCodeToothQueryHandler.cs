using AutoMapper;
using AutoMapper.QueryableExtensions;
using Dms.Common.Abstractions.Mediator;
using Dms.Common.Contracts.Models;
using Dms.Common.Domain.Queries.Tooth;
using Dms.Common.Infrastructure.Persistance;
using Microsoft.EntityFrameworkCore;

namespace Dms.Common.Api.Application.QueryHandlers.Tooth
{
    public sealed record SearchCodeToothQueryHandler : IQueryHandler<SearchCodeToothQuery, IEnumerable<ToothModel>>
    {
        private readonly IDbContext _dbContext;
        private readonly IMapper _mapper;

        public SearchCodeToothQueryHandler(IDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ToothModel>> Handle(SearchCodeToothQuery request, CancellationToken cancellationToken)
        {
            return await _dbContext.Tooth
                .Where(x => request.Codes.Contains(x.Code))
                        .ProjectTo<ToothModel>(_mapper.ConfigurationProvider)
                .ToListAsync(cancellationToken);
        }
    }
}
