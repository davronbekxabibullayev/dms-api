using AutoMapper;
using Dms.Common.Abstractions.Mediator;
using Dms.Common.Contracts.Models;
using Dms.Common.Domain.Queries.Profession;
using Dms.Common.Extensions;
using Dms.Common.Infrastructure.Persistance;
using Dms.Common.Models;


namespace Dms.Common.Api.Application.QueryHandlers.Profession
{
    public class GetProfessionsTableQueryHandler : IQueryHandler<GetProfessionsTableQuery, TableDataResult>
    {
        private readonly IDbContext _dbContext;
        private readonly IMapper _mapper;
        public GetProfessionsTableQueryHandler(IDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }
        public Task<TableDataResult> Handle(GetProfessionsTableQuery request, CancellationToken cancellationToken)
        {
            var queryResult = _dbContext.Professions
                .AsQueryable()
                .OrderBy(c => c.Name)
                .GetAsTable(request.Filter, out int total)
                .AsEnumerable();

            var professions = _mapper.Map<IEnumerable<ProfessionModel>>(queryResult);

            return Task.FromResult(new TableDataResult(professions, total));
        }
    }
}
