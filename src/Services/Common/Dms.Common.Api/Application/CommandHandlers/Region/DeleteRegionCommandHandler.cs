using Dms.Common.Abstractions.Mediator;
using Dms.Common.Domain.Commands.Region;
using Dms.Common.Infrastructure.Persistance;
using Dms.Common.Models;

namespace Dms.Common.Api.Application.CommandHandlers.Region
{
    public sealed record DeleteRegionCommandHandler : ICommandHandler<DeleteRegionCommand, ApiResult<bool>>
    {
        private readonly IDbContext _dbContext;

        public DeleteRegionCommandHandler(IDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<ApiResult<bool>> Handle(DeleteRegionCommand request, CancellationToken cancellationToken)
        {
            _dbContext.Regions
                       .Find(request.Id)
                       .IsDeleted = true;


            int result = await _dbContext.SaveChangesAsync(cancellationToken);

            return new ApiResult<bool>(result > 0, "Success");
        }
    }
}
