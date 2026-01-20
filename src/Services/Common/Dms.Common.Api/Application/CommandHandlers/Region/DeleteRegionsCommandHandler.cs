using Dms.Common.Abstractions.Mediator;
using Dms.Common.Domain.Commands.Region;
using Dms.Common.Infrastructure.Persistance;
using Dms.Common.Models;

namespace Dms.Common.Api.Application.CommandHandlers.Region
{
    public class DeleteRegionsCommandHandler : ICommandHandler<DeleteRegionsCommand, ApiResult<bool>>
    {
        private readonly IDbContext _dbContext;

        public DeleteRegionsCommandHandler(IDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<ApiResult<bool>> Handle(DeleteRegionsCommand command, CancellationToken cancellationToken)
        {
            _dbContext.Regions
                        .Where(x => command.Ids.Contains(x.Id))
                        .ToList()
                        .ForEach(x => x.IsDeleted = true);

            int result = await _dbContext.SaveChangesAsync(cancellationToken);

            return new ApiResult<bool>(result > 0, "Success");
        }
    }
}
