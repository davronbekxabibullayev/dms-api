using AutoMapper;
using AutoMapper.QueryableExtensions;
using Dms.Common.Abstractions.Mediator;
using Dms.Payment.Contract.Models;
using Dms.Payment.Domain.Queries.Invoice;
using Dms.Payment.Infrastructure.Persistance;
using Microsoft.EntityFrameworkCore;

namespace Dms.Payment.Api.Application.QueryHandlers.Invoice
{
    public sealed record GetInvoicesQueryHandler : IQueryHandler<GetInvoicesQuery, IEnumerable<InvoiceModel>>
    {
        private readonly PaymentDbContext _dbContext;
        private readonly IMapper _mapper;
        public GetInvoicesQueryHandler(PaymentDbContext dbContext, IMapper mapper)
        {
            _mapper = mapper;
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<InvoiceModel>> Handle(GetInvoicesQuery request, CancellationToken cancellationToken)
        {
            var models = await _dbContext.Invoices.
                ProjectTo<InvoiceModel>(_mapper.ConfigurationProvider).
                ToListAsync(cancellationToken);

            return models;
        }
    }
}
