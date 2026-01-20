using Dms.Common.Abstractions.Mediator;
using Dms.Payment.Contract.Models;

namespace Dms.Payment.Domain.Queries.Transaction
{
    public sealed record GetTransactionsQuery : IQuery<IEnumerable<TransactionModel>>
    {
    }
}
