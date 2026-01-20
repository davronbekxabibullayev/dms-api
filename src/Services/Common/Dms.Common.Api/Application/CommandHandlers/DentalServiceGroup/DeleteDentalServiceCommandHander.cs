using Dms.Common.Abstractions.Mediator;
using Dms.Common.Domain.Commands.DentalServiceGroup;
using Dms.Common.Infrastructure.Persistance;
using Dms.Core.Exceptions;

namespace Dms.Common.Api.Application.CommandHandlers.DentalServiceGroup
{
    public sealed record DeleteDentalServiceGroupCommandHander : ICommandHandler<DeleteDentalServiceGroupCommand, bool>
    {
        private readonly IDbContext _dbContext;
        public DeleteDentalServiceGroupCommandHander(IDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<bool> Handle(DeleteDentalServiceGroupCommand request, CancellationToken cancellationToken)
        {
            var entity = await _dbContext.DentalServiceGroups.FindAsync(request.Id, cancellationToken) ?? throw new NotFoundException();

            _dbContext.DentalServiceGroups.Remove(entity);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}
