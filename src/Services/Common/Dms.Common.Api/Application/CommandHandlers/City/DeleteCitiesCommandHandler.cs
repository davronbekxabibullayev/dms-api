using Dms.Common.Abstractions.Mediator;
using Dms.Common.Domain.Commands.City;
using Dms.Common.Infrastructure.Persistance;
using Dms.Common.Models;

namespace Dms.Common.Api.Application.CommandHandlers.City
{
    public class DeleteCitiesCommandHandler : ICommandHandler<DeleteCitiesCommand, ApiResult<bool>>
    {
        private readonly IDbContext _dbContext;

        public DeleteCitiesCommandHandler(IDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<ApiResult<bool>> Handle(DeleteCitiesCommand command, CancellationToken cancellationToken)
        {
            _dbContext.Cities.Where(x => command.Ids.Contains(x.Id))
                             .ToList()
                             .ForEach(x => x.IsDeleted = true);

            int result = await _dbContext.SaveChangesAsync(cancellationToken);

            return new ApiResult<bool>(result > 0, "Success");
        }
    }
}
