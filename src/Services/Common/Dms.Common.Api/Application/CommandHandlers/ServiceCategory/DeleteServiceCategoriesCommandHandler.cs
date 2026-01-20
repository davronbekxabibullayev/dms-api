using Dms.Common.Abstractions.Mediator;
using Dms.Common.Domain.Commands.ServiceCategory;
using Dms.Common.Infrastructure.Persistance;
using Dms.Common.Models;

namespace Dms.Common.Api.Application.CommandHandlers.ServiceCategory
{
    public sealed record DeleteServiceCategoriesCommandHandler : ICommandHandler<DeleteServiceCategoriesCommand, ApiResult<bool>>
    {
        private readonly IDbContext _dbContext;

        public DeleteServiceCategoriesCommandHandler(IDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<ApiResult<bool>> Handle(DeleteServiceCategoriesCommand command, CancellationToken cancellationToken)
        {
            _dbContext.ServiceCategories
                        .Where(x => command.Ids.Contains(x.Id))
                        .ToList()
                        .ForEach(x => x.IsDeleted = true);

            int result = await _dbContext.SaveChangesAsync(cancellationToken);

            return new ApiResult<bool>(result > 0, "Success");
        }
    }
}
