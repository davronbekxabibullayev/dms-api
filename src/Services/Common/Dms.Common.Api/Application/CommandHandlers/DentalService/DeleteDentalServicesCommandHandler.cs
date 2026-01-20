using Dms.Common.Abstractions.Mediator;
using Dms.Common.Domain.Commands.DentalService;
using Dms.Common.Infrastructure.Persistance;
using Dms.Common.Models;

namespace Dms.Common.Api.Application.CommandHandlers.DentalService
{
    public sealed record DeleteDentalServicesCommandHandler : ICommandHandler<DeleteDentalServicesCommand, ApiResult<bool>>
    {
        private readonly IDbContext _dbContext;

        public DeleteDentalServicesCommandHandler(IDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<ApiResult<bool>> Handle(DeleteDentalServicesCommand command, CancellationToken cancellationToken)
        {
            _dbContext.DentalServices
                        .Where(x => command.Ids.Contains(x.Id))
                        .ToList()
                        .ForEach(x => x.IsDeleted = true);

            int result = await _dbContext.SaveChangesAsync(cancellationToken);

            return new ApiResult<bool>(result > 0, "Success");
        }
    }
}
