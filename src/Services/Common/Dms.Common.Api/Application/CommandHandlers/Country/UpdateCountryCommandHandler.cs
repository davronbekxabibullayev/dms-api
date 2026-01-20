using Dms.Common.Abstractions.Mediator;
using Dms.Common.Domain.Commands.Country;
using Dms.Common.Infrastructure.Persistance.EntityFramework;
using Dms.Core.Exceptions;

namespace Dms.Common.Api.Application.CommandHandlers.Country
{
    public sealed record UpdateCountryCommandHandler : ICommandHandler<UpdateCountryCommand, Guid>
    {
        private readonly CommonDbContext _dbContext;
        public UpdateCountryCommandHandler(CommonDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<Guid> Handle(UpdateCountryCommand command, CancellationToken cancellationToken)
        {
            var entity = await _dbContext.Countries.FindAsync(command.Id) ?? throw new NotFoundException();

            entity.Name = command.Name ?? entity.Name;
            entity.NameRu = command.NameRu ?? entity.NameRu;
            entity.NameKa = command.NameKa ?? entity.NameKa;
            entity.NameUz = command.NameUz ?? entity.NameUz;
            entity.Code = command.Code ?? entity.Code;
            entity.DigitCode = command.DigitCode ?? entity.DigitCode;

            _dbContext.Countries.Update(entity);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return entity.Id;
        }
    }
}
