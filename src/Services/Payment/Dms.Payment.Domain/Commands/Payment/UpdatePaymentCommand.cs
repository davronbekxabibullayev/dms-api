using Dms.Common.Abstractions.Mediator;
using Dms.Common.Enums;
using System.ComponentModel.DataAnnotations;

namespace Dms.Payment.Domain.Commands.Payment
{
    public sealed record UpdatePaymentCommand([Required] Guid Id,
    double Amount,
        Guid InvoiceId,
        DateTimeOffset Date,
        PaymentType Type,
        string Description,
        string Basis) : ICommand<Guid>
    { }
}
