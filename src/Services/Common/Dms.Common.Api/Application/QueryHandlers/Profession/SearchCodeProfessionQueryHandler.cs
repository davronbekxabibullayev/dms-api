using AutoMapper;
using Dms.Common.Abstractions.Mediator;
using Dms.Common.Contracts.Models;
using Dms.Common.Domain.Queries.Profession;
using Dms.Common.Infrastructure.Persistance;
using Dms.Core.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Dms.Common.Api.Application.QueryHandlers.Profession
{
    public sealed record SearchCodeProfessionQueryHandler : IQueryHandler<SearchCodeProfessionQuery, ProfessionModel>
    {
        private readonly IDbContext _dbContext;
        private readonly IMapper _mapper;

        public SearchCodeProfessionQueryHandler(IDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }
        public async Task<ProfessionModel> Handle(SearchCodeProfessionQuery request, CancellationToken cancellationToken)
        {
            var profession = await _dbContext.Professions.FirstOrDefaultAsync(x => x.Code == request.Code, cancellationToken) ?? throw new NotFoundException();

            return _mapper.Map<ProfessionModel>(profession);
        }
    }
}
