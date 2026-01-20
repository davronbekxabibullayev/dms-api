using Dms.Common.Abstractions.Mediator;
using Dms.Common.Domain.Commands.Diagnose;
using Dms.Common.Infrastructure.Persistance;
using Dms.Common.Models;

namespace Dms.Common.Api.Application.CommandHandlers.Diagnose
{
    public sealed record DeleteDiagnoseCommandHandler : ICommandHandler<DeleteDiagnoseCommand, ApiResult<bool>>
    {
        private readonly IDbContext _dbContext;
        public DeleteDiagnoseCommandHandler(IDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<ApiResult<bool>> Handle(DeleteDiagnoseCommand request, CancellationToken cancellationToken)
        {
            _dbContext.Diagnoses
                        .Find(request.Id)
                        .IsDeleted = true;

            int result = await _dbContext.SaveChangesAsync(cancellationToken);

            return new ApiResult<bool>(result > 0, "Success");
        }
    }
}
