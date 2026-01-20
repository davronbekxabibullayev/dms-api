using Dms.Common.Abstractions.Mediator;
using Dms.Common.Domain.Commands.Country;
using Dms.Common.Domain.Commands.RestrictionReason;
using Dms.Common.Infrastructure.Persistance;
using Dms.Common.Models;

namespace Dms.Common.Api.Application.CommandHandlers.RestrictionReason
{
    public sealed record DeleteRestrictionReasonsCommandHandler : ICommandHandler<DeleteRestrictionReasonsCommand, ApiResult<bool>>
    {
        private readonly IDbContext _dbContext;

        public DeleteRestrictionReasonsCommandHandler(IDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<ApiResult<bool>> Handle(DeleteRestrictionReasonsCommand command, CancellationToken cancellationToken)
        {
            _dbContext.RestrictionReasons
                        .Where(x => command.Ids.Contains(x.Id))
                        .ToList()
                        .ForEach(x => x.IsDeleted = true);

            int result = await _dbContext.SaveChangesAsync(cancellationToken);

            return new ApiResult<bool>(result > 0, "Success");
        }
    }
}
