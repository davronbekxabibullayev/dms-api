using Dms.Common.Abstractions.Mediator;
using Dms.Common.Domain.Commands.City;
using Dms.Common.Infrastructure.Persistance;
using Dms.Common.Models;

namespace Dms.Common.Api.Application.CommandHandlers.City
{
    public sealed record DeleteCityCommandHandler : ICommandHandler<DeleteCityCommand, ApiResult<bool>>
    {
        private readonly IDbContext _dbContext;

        public DeleteCityCommandHandler(IDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<ApiResult<bool>> Handle(DeleteCityCommand command, CancellationToken cancellationToken)
        {
            _dbContext.Cities
                       .Find(command.Id)
                       .IsDeleted = true;


            int result = await _dbContext.SaveChangesAsync(cancellationToken);

            return new ApiResult<bool>(result > 0, "Success");
        }
    }
}
