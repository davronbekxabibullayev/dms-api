using AutoMapper;
using Dms.Common.Abstractions.Mediator;
using Dms.Common.Contracts.Models;
using Dms.Common.Domain.Queries.ServiceCategory;
using Dms.Common.Infrastructure.Persistance;
using Dms.Core.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Dms.Common.Api.Application.QueryHandlers.ServiceCategory
{
    public sealed record GetServiceCategoryQueryHandler : IQueryHandler<GetServiceCategoryQuery, ServiceCategoryModel>
    {
        private readonly IDbContext _dbContext;
        private readonly IMapper _mapper;

        public GetServiceCategoryQueryHandler(IDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }

        public async Task<ServiceCategoryModel> Handle(GetServiceCategoryQuery request, CancellationToken cancellationToken)
        {
            var serviceCategory = await _dbContext.ServiceCategories.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken) ?? throw new NotFoundException();

            return _mapper.Map<ServiceCategoryModel>(serviceCategory);
        }
    }
}
