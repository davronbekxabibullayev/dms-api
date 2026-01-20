using Dms.Common.Abstractions.Mediator;
using Dms.Payment.Contract.Models;

namespace Dms.Payment.Domain.Queries.Invoice
{
    public sealed record GetInvoiceQuery(Guid Id) : IQuery<InvoiceModel>
    {
    }
}
