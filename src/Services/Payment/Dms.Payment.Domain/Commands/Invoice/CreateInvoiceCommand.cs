using Dms.Common.Abstractions.Mediator;
using Dms.Common.Enums;
using System.ComponentModel.DataAnnotations;

namespace Dms.Payment.Domain.Commands.Invoice
{
    public sealed record CreateInvoiceCommand([Required] Guid ReceptId,
        [Required] DateTimeOffset Date,
        [Required] double Price,
        [Required] double EmployeeId,
        [Required] double Discont,
        [Required] TermType DiscontType,
        [Required] double TotalPrice) : ICommand<Guid>
    {
    }

}
