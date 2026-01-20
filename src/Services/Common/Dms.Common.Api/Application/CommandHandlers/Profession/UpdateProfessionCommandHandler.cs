using AutoMapper;
using Dms.Common.Abstractions.Mediator;
using Dms.Common.Domain.Commands.Profession;
using Dms.Common.Infrastructure.Persistance;
using Dms.Core.Exceptions;

namespace Dms.Common.Api.Application.CommandHandlers.Profession
{
    public sealed record UpdateProfessionCommandHandler : ICommandHandler<UpdateProfessionCommand, Guid>
    {
        private readonly IDbContext _dbContext;
        private readonly IMapper _mapper;

        public UpdateProfessionCommandHandler(IDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }
        public async Task<Guid> Handle(UpdateProfessionCommand request, CancellationToken cancellationToken)
        {
            var entity = await _dbContext.Professions.FindAsync(request.Id);

            if (entity == null)
                throw new NotFoundException();

            var profession = _mapper.Map(request, entity);

            _dbContext.Professions.Update(profession);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return profession.Id;
        }
    }
}
