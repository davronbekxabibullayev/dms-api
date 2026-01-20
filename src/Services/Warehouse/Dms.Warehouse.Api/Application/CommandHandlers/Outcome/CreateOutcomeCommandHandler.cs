using AutoMapper;
using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Dms.Warehouse.Domain.Commands.Outcome;
using Dms.Warehouse.Infrastructure.Persistance;
using Microsoft.EntityFrameworkCore;

namespace Dms.Warehouse.Api.Application.CommandHandlers.Outcome
{
    public sealed record CreateOutcomeCommandHandler : ICommandHandler<CreateOutcomeCommand, Guid>
    {
        private readonly IDbContext _context;
        private readonly IMapper _mapper;

        public CreateOutcomeCommandHandler(IDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        public async Task<Guid> Handle(CreateOutcomeCommand request, CancellationToken cancellationToken)
        {
            var outcome = await _context.ProductOutcomes
                                               .FirstOrDefaultAsync(x => x.Date == request.Date, cancellationToken);

            if (outcome != null)
            {
                throw new DublicationException("ProductIncome");
            }

            outcome = _mapper.Map(request, outcome);

            await _context.ProductOutcomes.AddAsync(outcome, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return outcome.Id;
        }
    }
}
