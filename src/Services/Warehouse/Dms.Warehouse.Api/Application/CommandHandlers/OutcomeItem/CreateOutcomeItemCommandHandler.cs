using AutoMapper;
using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Dms.Warehouse.Domain.Commands.OutcomeItem;
using Dms.Warehouse.Infrastructure.Persistance;
using Microsoft.EntityFrameworkCore;

namespace Dms.Warehouse.Api.Application.CommandHandlers.OutcomeItem
{
    public sealed record CreateOutcomeItemCommandHandler : ICommandHandler<CreateOutcomeItemCommand, Guid>
    {
        private readonly IDbContext _context;
        private readonly IMapper _mapper;

        public CreateOutcomeItemCommandHandler(IDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        public async Task<Guid> Handle(CreateOutcomeItemCommand request, CancellationToken cancellationToken)
        {
            var outcomeItem = await _context.ProductOutcomeItems
                                                  .FirstOrDefaultAsync(x => x.SkuId == request.ProductId && x.OutcomeId == request.ProductOutcomeId, cancellationToken);

            if (outcomeItem != null)
            {
                throw new DublicationException("ProductOutcomeItem");
            }

            if (!await _context.Products.AnyAsync(x => x.Id == request.ProductId, cancellationToken))
            {
                throw new NotFoundException("Product is not found!");
            }

            if (!await _context.ProductIncomes.AnyAsync(x => x.Id == request.ProductOutcomeId, cancellationToken))
            {
                throw new NotFoundException("ProductIncome is not found!");
            }

            outcomeItem = _mapper.Map(request, outcomeItem);

            await _context.ProductOutcomeItems.AddAsync(outcomeItem, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return outcomeItem.Id;
        }
    }
}
