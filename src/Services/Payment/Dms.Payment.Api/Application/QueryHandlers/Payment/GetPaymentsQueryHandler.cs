using AutoMapper;
using AutoMapper.QueryableExtensions;
using Dms.Common.Abstractions.Mediator;
using Dms.Payment.Contract.Models;
using Dms.Payment.Domain.Queries.Payment;
using Dms.Payment.Infrastructure.Persistance;
using Microsoft.EntityFrameworkCore;

namespace Dms.Payment.Api.Application.QueryHandlers.Payment
{
    public sealed record GetPaymentsQueryHandler : IQueryHandler<GetPaymentsQuery, IEnumerable<PaymentModel>>
    {
        private readonly PaymentDbContext _dbContext;
        private readonly IMapper _mapper;
        public GetPaymentsQueryHandler(PaymentDbContext dbContext, IMapper mapper)
        {
            _mapper = mapper;
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<PaymentModel>> Handle(GetPaymentsQuery request, CancellationToken cancellationToken)
        {
            var models = await _dbContext.Payments.
                ProjectTo<PaymentModel>(_mapper.ConfigurationProvider).
                ToListAsync(cancellationToken);

            return models;
        }
    }
}
