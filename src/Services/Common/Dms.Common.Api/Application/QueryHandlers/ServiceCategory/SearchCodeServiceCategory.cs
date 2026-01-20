using AutoMapper;
using Dms.Common.Abstractions.Mediator;
using Dms.Common.Contracts.Models;
using Dms.Common.Domain.Queries.ServiceCategory;
using Dms.Common.Infrastructure.Persistance;
using Dms.Core.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Dms.Common.Api.Application.QueryHandlers.ServiceCategory
{
    public sealed record SearchCodeServiceCategoryQueryHandler : IQueryHandler<SearchCodeServiceCategoryQuery, ServiceCategoryModel>
    {
        private readonly IDbContext _dbContext;
        private readonly IMapper _mapper;

        public SearchCodeServiceCategoryQueryHandler(IDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }
        public async Task<ServiceCategoryModel> Handle(SearchCodeServiceCategoryQuery request, CancellationToken cancellationToken)
        {
            var serviceCategory = await _dbContext.ServiceCategories.FirstOrDefaultAsync(x => x.Code == request.Code, cancellationToken) ?? throw new NotFoundException();

            return _mapper.Map<ServiceCategoryModel>(serviceCategory);
        }
    }
}
