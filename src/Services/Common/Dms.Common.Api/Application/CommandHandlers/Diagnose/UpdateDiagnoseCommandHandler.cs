using AutoMapper;
using Dms.Common.Abstractions.Mediator;
using Dms.Common.Domain.Commands.Diagnose;
using Dms.Common.Infrastructure.Persistance;
using Dms.Core.Exceptions;

namespace Dms.Common.Api.Application.CommandHandlers.Diagnose
{
    public sealed record UpdateDiagnoseCommandHandler : ICommandHandler<UpdateDiagnoseCommand, Guid>
    {
        private readonly IDbContext _dbContext;
        private readonly IMapper _mapper;
        public UpdateDiagnoseCommandHandler(IDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }
        public async Task<Guid> Handle(UpdateDiagnoseCommand request, CancellationToken cancellationToken)
        {
            var entity = await _dbContext.Diagnoses.FindAsync(request.Id);

            if (entity == null)
                throw new NotFoundException();

            var diagnose = _mapper.Map(request, entity);

            _dbContext.Diagnoses.Update(diagnose);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return diagnose.Id;
        }
    }
}
