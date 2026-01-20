using Dms.Common.Abstractions.Mediator;
using Dms.Common.Domain.Commands.Specialization;
using Dms.Common.Infrastructure.Persistance;
using Dms.Common.Models;

namespace Dms.Common.Api.Application.CommandHandlers.Specialization
{
    public sealed class DeleteSpecializationsCommandHandler : ICommandHandler<DeleteSpecializationsCommand, ApiResult<bool>>
    {
        private readonly IDbContext _dbContext;

        public DeleteSpecializationsCommandHandler(IDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<ApiResult<bool>> Handle(DeleteSpecializationsCommand command, CancellationToken cancellationToken)
        {
            _dbContext.Specializations
                        .Where(x => command.Ids.Contains(x.Id))
                        .ToList()
                        .ForEach(x => x.IsDeleted = true);

            int result = await _dbContext.SaveChangesAsync(cancellationToken);

            return new ApiResult<bool>(result > 0, "Success");
        }
    }
}
