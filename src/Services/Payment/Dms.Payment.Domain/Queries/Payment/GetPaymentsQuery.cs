using Dms.Common.Abstractions.Mediator;
using Dms.Payment.Contract.Models;

namespace Dms.Payment.Domain.Queries.Payment
{
    public sealed record GetPaymentsQuery : IQuery<IEnumerable<PaymentModel>>
    {
    }
}
