using AutoMapper;
using Dms.Common.Abstractions.Mediator;
using Dms.Common.Domain.Commands.Diagnose;
using Dms.Common.Infrastructure.Persistance;
using Dms.Core.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Dms.Common.Api.Application.CommandHandlers.Diagnose
{
    public sealed record CreateDiagnoseCommandHandler : ICommandHandler<CreateDiagnoseCommand, Guid>
    {
        private readonly IDbContext _dbContext;
        private readonly IMapper _mapper;

        public CreateDiagnoseCommandHandler(IDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }
        public async Task<Guid> Handle(CreateDiagnoseCommand request, CancellationToken cancellationToken)
        {
            var entity = await _dbContext.Diagnoses.FirstOrDefaultAsync(x => x.Code == request.Code, cancellationToken);

            if (entity != null)
                throw new DublicationException();

            var diagnose = _mapper.Map(request, entity);
            diagnose.Actual = true;

            await _dbContext.Diagnoses.AddAsync(diagnose, cancellationToken);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return diagnose.Id;
        }
    }
}
