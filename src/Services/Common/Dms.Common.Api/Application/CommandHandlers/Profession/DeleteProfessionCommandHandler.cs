using Dms.Common.Abstractions.Mediator;
using Dms.Common.Domain.Commands.Profession;
using Dms.Common.Infrastructure.Persistance;
using Dms.Common.Models;

namespace Dms.Common.Api.Application.CommandHandlers.Profession
{
    public sealed record DeleteProfessionCommandHandler : ICommandHandler<DeleteProfessionCommand, ApiResult<bool>>
    {
        private readonly IDbContext _dbContext;

        public DeleteProfessionCommandHandler(IDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<ApiResult<bool>> Handle(DeleteProfessionCommand request, CancellationToken cancellationToken)
        {
            _dbContext.Professions
                        .Find(request.Id)
                        .IsDeleted = true;


            int result = await _dbContext.SaveChangesAsync(cancellationToken);

            return new ApiResult<bool>(result > 0, "Success");
        }
    }
}
