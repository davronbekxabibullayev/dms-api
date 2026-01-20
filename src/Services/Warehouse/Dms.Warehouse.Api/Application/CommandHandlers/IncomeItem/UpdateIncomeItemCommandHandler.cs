using AutoMapper;
using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Dms.Warehouse.Domain.Commands.IncomeItem;
using Dms.Warehouse.Infrastructure.Persistance;
using Microsoft.EntityFrameworkCore;

namespace Dms.Warehouse.Api.Application.CommandHandlers.IncomeItem
{
    public sealed record UpdateIncomeItemCommandHandler : ICommandHandler<UpdateIncomeItemCommand, Guid>
    {
        private readonly IDbContext _context;
        private readonly IMapper _mapper;

        public UpdateIncomeItemCommandHandler(IDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        public async Task<Guid> Handle(UpdateIncomeItemCommand request, CancellationToken cancellationToken)
        {
            var incomeItem = await _context.ProductIncomeItems
                                                  .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

            if (incomeItem == null)
            {
                throw new NotFoundException("ProductIncomeItem is not found!");
            }

            if (!await _context.Products.AnyAsync(x => x.Id == request.ProductId, cancellationToken))
            {
                throw new NotFoundException("Product is not found!");
            }

            if (!await _context.ProductIncomes.AnyAsync(x => x.Id == request.ProductIncomeId, cancellationToken))
            {
                throw new NotFoundException("ProductIncome is not found!");
            }

            incomeItem = _mapper.Map(request, incomeItem);

            _context.ProductIncomeItems.Update(incomeItem);
            await _context.SaveChangesAsync(cancellationToken);

            return incomeItem.Id;
        }
    }
}
