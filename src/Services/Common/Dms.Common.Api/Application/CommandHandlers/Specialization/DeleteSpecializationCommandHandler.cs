using Dms.Common.Abstractions.Mediator;
using Dms.Common.Domain.Commands.Specialization;
using Dms.Common.Infrastructure.Persistance;
using Dms.Common.Models;

namespace Dms.Common.Api.Application.CommandHandlers.Specialization
{
    public sealed record DeleteSpecializationCommandHandler : ICommandHandler<DeleteSpecializationCommand, ApiResult<bool>>
    {
        private readonly IDbContext _dbContext;

        public DeleteSpecializationCommandHandler(IDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<ApiResult<bool>> Handle(DeleteSpecializationCommand request, CancellationToken cancellationToken)
        {
            _dbContext.ServiceCategories
                       .Find(request.Id)
                       .IsDeleted = true;


            int result = await _dbContext.SaveChangesAsync(cancellationToken);

            return new ApiResult<bool>(result > 0, "Success");
        }
    }
}
