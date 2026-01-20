using AutoMapper;
using Dms.Common.Abstractions.Mediator;
using Dms.Common.Contracts.Models;
using Dms.Common.Domain.Queries.ServiceCategory;
using Dms.Common.Extensions;
using Dms.Common.Infrastructure.Persistance;
using Dms.Common.Models;

namespace Dms.Common.Api.Application.QueryHandlers.ServiceCategory
{
    public class GetServiceCategoriesTableQueryHandler : IQueryHandler<GetServiceCategoriesTableQuery, TableDataResult>
    {
        private readonly IDbContext _dbContext;
        private readonly IMapper _mapper;
        public GetServiceCategoriesTableQueryHandler(IDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }
        public Task<TableDataResult> Handle(GetServiceCategoriesTableQuery request, CancellationToken cancellationToken)
        {
            var queryResult = _dbContext.ServiceCategories
                .AsQueryable()
                .OrderBy(c => c.Name)
                .GetAsTable(request.Filter, out int total)
                .AsEnumerable();

            var serviceCategories = _mapper.Map<IEnumerable<ServiceCategoryModel>>(queryResult);

            return Task.FromResult(new TableDataResult(serviceCategories, total));
        }
    }
}
