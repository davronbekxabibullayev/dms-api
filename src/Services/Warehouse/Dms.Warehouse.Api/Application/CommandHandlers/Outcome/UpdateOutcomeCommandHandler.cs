using AutoMapper;
using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Dms.Warehouse.Domain.Commands.Outcome;
using Dms.Warehouse.Infrastructure.Persistance;
using Microsoft.EntityFrameworkCore;

namespace Dms.Warehouse.Api.Application.CommandHandlers.Outcome
{
    public sealed record UpdateOutcomeCommandHandler : ICommandHandler<UpdateOutcomeCommand, Guid>
    {
        private readonly IDbContext _context;
        private readonly IMapper _mapper;

        public UpdateOutcomeCommandHandler(IDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        public async Task<Guid> Handle(UpdateOutcomeCommand request, CancellationToken cancellationToken)
        {
            var outcome = await _context.ProductOutcomes
                                               .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

            if (outcome == null)
            {
                throw new NotFoundException("ProductOutcome is not found!");
            }

            outcome = _mapper.Map(request, outcome);

            _context.ProductOutcomes.Update(outcome);
            await _context.SaveChangesAsync(cancellationToken);

            return outcome.Id;
        }
    }
}
