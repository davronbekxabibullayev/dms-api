using Dms.Common.Abstractions.Mediator;
using Dms.Common.Domain.Commands.DentalService;
using Dms.Common.Infrastructure.Persistance;
using Dms.Core.Exceptions;

namespace Dms.Common.Api.Application.CommandHandlers.Country
{
    public sealed record DeleteDentalServiceCommandHandler : ICommandHandler<DeleteDentalServiceCommand, bool>
    {
        private readonly IDbContext _dbContext;

        public DeleteDentalServiceCommandHandler(IDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<bool> Handle(DeleteDentalServiceCommand command, CancellationToken cancellationToken)
        {
            var entity = _dbContext.DentalServices.Find(command.Id) ?? throw new NotFoundException();

            entity.IsDeleted = true;

            _dbContext.DentalServices.Update(entity);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}
