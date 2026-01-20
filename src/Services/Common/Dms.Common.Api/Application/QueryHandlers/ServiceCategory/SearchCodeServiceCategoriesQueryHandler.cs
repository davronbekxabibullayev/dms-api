using AutoMapper;
using AutoMapper.QueryableExtensions;
using Dms.Common.Abstractions.Mediator;
using Dms.Common.Contracts.Models;
using Dms.Common.Domain.Queries.ServiceCategory;
using Dms.Common.Infrastructure.Persistance;
using Microsoft.EntityFrameworkCore;

namespace Dms.Common.Api.Application.QueryHandlers.ServiceCategory
{
    public sealed record SearchCodeServiceCategoriesQueryHandler : IQueryHandler<SearchCodeServiceCategoriesQuery, IEnumerable<ServiceCategoryModel>>
    {
        private readonly IDbContext _dbContext;
        private readonly IMapper _mapper;

        public SearchCodeServiceCategoriesQueryHandler(IDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ServiceCategoryModel>> Handle(SearchCodeServiceCategoriesQuery request, CancellationToken cancellationToken)
        {
            return await _dbContext.ServiceCategories
                .Where(x => request.Codes.Contains(x.Code))
                        .ProjectTo<ServiceCategoryModel>(_mapper.ConfigurationProvider)
                .ToListAsync(cancellationToken);
        }
    }
}
