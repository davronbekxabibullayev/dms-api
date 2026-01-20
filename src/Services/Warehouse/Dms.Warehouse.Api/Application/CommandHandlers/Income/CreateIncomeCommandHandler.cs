using AutoMapper;
using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Dms.Warehouse.Domain.Commands.Income;
using Dms.Warehouse.Infrastructure.Persistance;
using Microsoft.EntityFrameworkCore;

namespace Dms.Warehouse.Api.Application.CommandHandlers.Income
{
    public class CreateIncomeCommandHandler : ICommandHandler<CreateIncomeCommand, Guid>
    {
        private readonly IDbContext _context;
        private readonly IMapper _mapper;

        public CreateIncomeCommandHandler(IDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        public async Task<Guid> Handle(CreateIncomeCommand request, CancellationToken cancellationToken)
        {
            var income = await _context.ProductIncomes
                                              .FirstOrDefaultAsync(x => x.Date == request.Date, cancellationToken);

            if (income != null)
            {
                throw new DublicationException("ProductIncome");
            }

            income = _mapper.Map(request, income);

            await _context.ProductIncomes.AddAsync(income, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return income.Id;
        }
    }
}
