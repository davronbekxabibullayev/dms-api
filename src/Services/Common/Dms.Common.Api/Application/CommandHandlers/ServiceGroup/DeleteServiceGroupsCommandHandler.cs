using Dms.Common.Abstractions.Mediator;
using Dms.Common.Domain.Commands.ServiceGroup;
using Dms.Common.Infrastructure.Persistance;
using Dms.Common.Models;

namespace Dms.Common.Api.Application.CommandHandlers.ServiceGroup
{
    public class DeleteServiceGroupsCommandHandler : ICommandHandler<DeleteServiceGroupsCommand, ApiResult<bool>>
    {
        private readonly IDbContext _dbContext;

        public DeleteServiceGroupsCommandHandler(IDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<ApiResult<bool>> Handle(DeleteServiceGroupsCommand command, CancellationToken cancellationToken)
        {
            _dbContext.ServiceGroups
                        .Where(x => command.Ids.Contains(x.Id))
                        .ToList()
                        .ForEach(x => x.IsDeleted = true);

            int result = await _dbContext.SaveChangesAsync(cancellationToken);

            return new ApiResult<bool>(result > 0, "Success");
        }
    }
}
