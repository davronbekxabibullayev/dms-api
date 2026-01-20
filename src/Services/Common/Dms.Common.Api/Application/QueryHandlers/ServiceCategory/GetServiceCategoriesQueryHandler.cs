using AutoMapper;
using AutoMapper.QueryableExtensions;
using Dms.Common.Abstractions.Mediator;
using Dms.Common.Contracts.Models;
using Dms.Common.Domain.Queries.ServiceCategory;
using Dms.Common.Infrastructure.Persistance;

namespace Dms.Common.Api.Application.QueryHandlers.ServiceCategory
{
    public sealed record GetServiceCategoriessQueryHandler : IQueryHandler<GetServiceCategoriesQuery, IEnumerable<ServiceCategoryModel>>
    {
        private readonly IDbContext _dbContext;
        private readonly IMapper _mapper;

        public GetServiceCategoriessQueryHandler(IDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }

        public Task<IEnumerable<ServiceCategoryModel>> Handle(GetServiceCategoriesQuery request, CancellationToken cancellationToken)
        {
            var serviceCategoriesList = _dbContext.ServiceCategories.ProjectTo<ServiceCategoryModel>(_mapper.ConfigurationProvider).AsEnumerable();

            return Task.FromResult(serviceCategoriesList);
        }
    }
}
