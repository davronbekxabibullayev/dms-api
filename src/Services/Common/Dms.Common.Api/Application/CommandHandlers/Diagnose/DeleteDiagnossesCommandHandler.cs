using Dms.Common.Abstractions.Mediator;
using Dms.Common.Domain.Commands.Diagnose;
using Dms.Common.Infrastructure.Persistance;
using Dms.Common.Models;

namespace Dms.Common.Api.Application.CommandHandlers.Diagnose
{
    public class DeleteDiagnossesCommandHandler : ICommandHandler<DeleteDiagnossesCommand, ApiResult<bool>>
    {
        private readonly IDbContext _dbContext;

        public DeleteDiagnossesCommandHandler(IDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<ApiResult<bool>> Handle(DeleteDiagnossesCommand command, CancellationToken cancellationToken)
        {
            _dbContext.Diagnoses
                        .Where(x => command.Ids.Contains(x.Id))
                        .ToList()
                        .ForEach(x => x.IsDeleted = true);

            int result = await _dbContext.SaveChangesAsync(cancellationToken);

            return new ApiResult<bool>(result > 0, "Success");
        }
    }
}
