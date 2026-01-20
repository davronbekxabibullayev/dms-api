using Dms.Common.Abstractions.Mediator;
using Dms.Common.Domain.Commands.Country;
using Dms.Common.Infrastructure.Persistance;
using Dms.Common.Models;

namespace Dms.Common.Api.Application.CommandHandlers.Country
{
    public sealed record DeleteCountryCommandHandler : ICommandHandler<DeleteCountryCommand, ApiResult<bool>>
    {
        private readonly IDbContext _dbContext;

        public DeleteCountryCommandHandler(IDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<ApiResult<bool>> Handle(DeleteCountryCommand command, CancellationToken cancellationToken)
        {
            _dbContext.Countries
                        .Find(command.Id)
                        .IsDeleted = true;


            int result = await _dbContext.SaveChangesAsync(cancellationToken);

            return new ApiResult<bool>(result > 0, "Success");
        }
    }
}
