using Dms.Common.Abstractions.Mediator;
using Dms.Common.Domain.Commands.Country;
using Dms.Common.Infrastructure.Persistance;
using Dms.Common.Models;

namespace Dms.Common.Api.Application.CommandHandlers.Country
{
    public sealed record DeleteCountriesCommandHandler : ICommandHandler<DeleteCountriesCommand, ApiResult<bool>>
    {
        private readonly IDbContext _dbContext;

        public DeleteCountriesCommandHandler(IDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<ApiResult<bool>> Handle(DeleteCountriesCommand command, CancellationToken cancellationToken)
        {
            _dbContext.Countries
                        .Where(x => command.Ids.Contains(x.Id))
                        .ToList()
                        .ForEach(x => x.IsDeleted = true);

            int result = await _dbContext.SaveChangesAsync(cancellationToken);

            return new ApiResult<bool>(result > 0, "Success");
        }
    }
}
