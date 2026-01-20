using Dms.Common.Abstractions.Mediator;
using Dms.Payment.Contract.Models;

namespace Dms.Payment.Domain.Queries.Payment
{
    public sealed record GetPaymentQuery(Guid Id) : IQuery<PaymentModel>
    {
    }
}
