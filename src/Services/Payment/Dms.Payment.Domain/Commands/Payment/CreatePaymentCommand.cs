using Dms.Common.Abstractions.Mediator;
using Dms.Common.Enums;
using System.ComponentModel.DataAnnotations;

namespace Dms.Payment.Domain.Commands.Payment
{
    public sealed record CreatePaymentCommand([Required] double Amount,
        [Required] Guid InvoiceId,
        [Required] DateTimeOffset Date,
        [Required] PaymentType Type,
        [Required] string Description,
        [Required] string Basis) : ICommand<Guid>
    { }
}
