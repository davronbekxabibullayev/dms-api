using AutoMapper;
using Dms.Common.Abstractions.Mediator;
using Dms.Common.Domain.Commands.Profession;
using Dms.Common.Infrastructure.Persistance;
using Dms.Core.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Dms.Common.Api.Application.CommandHandlers.Profession
{
    public sealed record CreateProfessionCommandHandler : ICommandHandler<CreateProfessionCommand, Guid>
    {
        private readonly IDbContext _dbContext;
        private readonly IMapper _mapper;

        public CreateProfessionCommandHandler(IDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }
        public async Task<Guid> Handle(CreateProfessionCommand request, CancellationToken cancellationToken)
        {
            var entity = await _dbContext.Professions.
                FirstOrDefaultAsync(x => x.Code == request.Code, cancellationToken);

            if (entity != null)
                throw new DublicationException();

            var profession = new Domain.Entities.Profession()
            {
                Code = request.Code,
                Name = request.Name,
                NameKa = request.NameKa,
                NameRu = request.NameRu,
                NameUz = request.NameUz
            };

            await _dbContext.Professions.AddAsync(profession);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return profession.Id;
        }
    }
}
