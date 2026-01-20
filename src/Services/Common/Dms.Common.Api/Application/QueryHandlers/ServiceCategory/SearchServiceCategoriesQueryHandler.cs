using AutoMapper;
using AutoMapper.QueryableExtensions;
using Dms.Common.Abstractions.Mediator;
using Dms.Common.Contracts.Models;
using Dms.Common.Domain.Queries.ServiceCategory;
using Dms.Common.Infrastructure.Persistance;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace Dms.Common.Api.Application.QueryHandlers.ServiceCategory
{
    public sealed record SearchServiceCategoriesQueryHandler : IQueryHandler<SearchServiceCategoriesQuery, IEnumerable<ServiceCategoryModel>>
    {
        private readonly IDbContext _dbContext;
        private readonly IMapper _mapper;

        public SearchServiceCategoriesQueryHandler(IDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ServiceCategoryModel>> Handle(SearchServiceCategoriesQuery request, CancellationToken cancellationToken)
        {
            var name = request.Name.Trim().ToLower();

            return await _dbContext.ServiceCategories
                .Where(x => x.Name.ToLower().StartsWith(name) ||
                            x.NameUz.ToLower().StartsWith(name) ||
                            x.NameRu.ToLower().StartsWith(name) ||
                            x.NameKa.ToLower().StartsWith(name)).ProjectTo<ServiceCategoryModel>(_mapper.ConfigurationProvider)
                .ToListAsync(cancellationToken);
        }
    }
}


