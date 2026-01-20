using Dms.Common.Abstractions.Mediator;
using Dms.Common.Domain.Commands.ServiceCategory;
using Dms.Common.Infrastructure.Persistance;
using Dms.Common.Models;

namespace Dms.Common.Api.Application.CommandHandlers.ServiceCategory
{
    public sealed record DeleteServiceCategoryCommandHandler : ICommandHandler<DeleteServiceCategoryCommand, ApiResult<bool>>
    {
        private readonly IDbContext _dbContext;
        public DeleteServiceCategoryCommandHandler(IDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<ApiResult<bool>> Handle(DeleteServiceCategoryCommand request, CancellationToken cancellationToken)
        {
            _dbContext.ServiceCategories
                        .Find(request.Id)
                        .IsDeleted = true;


            int result = await _dbContext.SaveChangesAsync(cancellationToken);

            return new ApiResult<bool>(result > 0, "Success");
        }
    }
}
