using Dms.Common.Abstractions.Mediator;
using Dms.Common.Enums;
using System.ComponentModel.DataAnnotations;

namespace Dms.Payment.Domain.Commands.Invoice
{
    public sealed record UpdateInvoiceCommand([Required] Guid Id,
        double Price,
        Guid ReceptId,
        double Discont,
        double EmployeeId,
        DateTimeOffset Date,
        TermType DiscontType,
        double TotalPrice) : ICommand<Guid>
    { }
}
