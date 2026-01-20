using AutoMapper;
using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Dms.Warehouse.Domain.Commands.Income;
using Dms.Warehouse.Infrastructure.Persistance;
using Microsoft.EntityFrameworkCore;

namespace Dms.Warehouse.Api.Application.CommandHandlers.Income
{
    public sealed record UpdateIncomeCommandHandler : ICommandHandler<UpdateIncomeCommand, Guid>
    {
        private readonly IDbContext _context;
        private readonly IMapper _mapper;

        public UpdateIncomeCommandHandler(IDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        public async Task<Guid> Handle(UpdateIncomeCommand request, CancellationToken cancellationToken)
        {
            var income = await _context.ProductIncomes
                                              .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

            if (income == null)
            {
                throw new NotFoundException("ProductIncome is not found!");
            }

            income = _mapper.Map(request, income);

            _context.ProductIncomes.Update(income);
            await _context.SaveChangesAsync(cancellationToken);

            return income.Id;
        }
    }
}
