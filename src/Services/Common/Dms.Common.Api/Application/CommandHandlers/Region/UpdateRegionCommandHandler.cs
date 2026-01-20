using AutoMapper;
using Dms.Common.Abstractions.Mediator;
using Dms.Common.Domain.Commands.Region;
using Dms.Common.Infrastructure.Persistance;
using Dms.Core.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Dms.Common.Api.Application.CommandHandlers.Region
{
    public sealed record UpdateRegionCommandHandler : ICommandHandler<UpdateRegionCommand, Guid>
    {
        private readonly IDbContext _dbContext;
        private readonly IMapper _mapper;

        public UpdateRegionCommandHandler(IDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }
        public async Task<Guid> Handle(UpdateRegionCommand request, CancellationToken cancellationToken)
        {
            var entity = await _dbContext.Regions.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

            if (entity == null)
                throw new NotFoundException();

            entity.Name = request.Name ?? entity.Name;
            entity.NameRu = request.NameRu ?? entity.NameRu;
            entity.NameKa = request.NameKa ?? entity.NameKa;
            entity.NameUz = request.NameUz ?? entity.NameUz;
            entity.Code = request.Code ?? entity.Code;
            entity.DigitCode = request.DigitCode ?? entity.DigitCode;
            entity.CountryId = request.CountryId;

            _dbContext.Regions.Update(entity);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return entity.Id;
        }
    }
}
