using AutoMapper;
using Dms.Common.Abstractions.Mediator;
using Dms.Common.Contracts.Models;
using Dms.Common.Domain.Queries.Specialization;
using Dms.Common.Extensions;
using Dms.Common.Infrastructure.Persistance;
using Dms.Common.Models;
using Microsoft.EntityFrameworkCore;

namespace Dms.Common.Api.Application.QueryHandlers.Specialization
{
    public class GetSpecializationsTableQueryHandler : IQueryHandler<
        GetSpecializationsTableQuery, TableDataResult>
    {
        private readonly IDbContext _dbContext;
        private readonly IMapper _mapper;
        public GetSpecializationsTableQueryHandler(IDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }
        public Task<TableDataResult> Handle(GetSpecializationsTableQuery request, CancellationToken cancellationToken)
        {
            var queryResult = _dbContext.Specializations
                .AsQueryable()
                .Include(i => i.Profession)
                .OrderBy(c => c.Name)
                .GetAsTable(request.Filter, out int total)
                .AsEnumerable();

            var specializations = _mapper.Map<IEnumerable<SpecializationModel>>(queryResult);

            return Task.FromResult(new TableDataResult(specializations, total));
        }
    }
}
