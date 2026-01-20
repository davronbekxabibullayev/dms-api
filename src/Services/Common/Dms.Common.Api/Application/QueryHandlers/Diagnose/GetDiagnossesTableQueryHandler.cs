using AutoMapper;
using Dms.Common.Abstractions.Mediator;
using Dms.Common.Contracts.Models;
using Dms.Common.Domain.Queries.Diagnose;
using Dms.Common.Extensions;
using Dms.Common.Infrastructure.Persistance;
using Dms.Common.Models;

namespace Dms.Common.Api.Application.QueryHandlers.Diagnose
{
    public class GetDiagnossesTableQueryHandler : IQueryHandler<GetDiagnossesTableQuery, TableDataResult>
    {
        private readonly IDbContext _dbContext;
        private readonly IMapper _mapper;
        public GetDiagnossesTableQueryHandler(IDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }
        public Task<TableDataResult> Handle(GetDiagnossesTableQuery request, CancellationToken cancellationToken)
        {
            var queryResult = _dbContext.Diagnoses
                .AsQueryable()
                .OrderBy(c => c.Name)
                .GetAsTable(request.Filter, out int total)
                .AsEnumerable();

            var diagnoses = _mapper.Map<IEnumerable<DiagnoseModel>>(queryResult);

            return Task.FromResult(new TableDataResult(diagnoses, total));
        }
    }
}
