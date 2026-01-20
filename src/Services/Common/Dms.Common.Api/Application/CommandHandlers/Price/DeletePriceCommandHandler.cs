using Dms.Common.Abstractions.Mediator;
using Dms.Common.Domain.Commands.Price;
using Dms.Common.Infrastructure.Persistance;
using Dms.Common.Models;
using Dms.Core.Exceptions;

namespace Dms.Common.Api.Application.CommandHandlers.Price
{
    public sealed record DeletePriceCommandHandler : ICommandHandler<DeletePriceCommand, ApiResult<bool>>
    {
        private readonly IDbContext _dbContext;
        public DeletePriceCommandHandler(IDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<ApiResult<bool>> Handle(DeletePriceCommand request, CancellationToken cancellationToken)
        {
            var entity = await _dbContext.Prices.FindAsync(request.Id);

            if (entity == null)
                throw new NotFoundException();

            _dbContext.Prices.Remove(entity);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return new ApiResult<bool>(true, "Success");
        }
    }
}
