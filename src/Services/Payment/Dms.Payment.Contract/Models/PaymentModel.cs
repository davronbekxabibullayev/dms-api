using Dms.Common.Enums;

namespace Dms.Payment.Contract.Models
{
    public sealed record PaymentModel(double Amount,
        Guid InvoiceId,
        DateTimeOffset Date,
        PaymentType Type,
        string Description,
        string Basis
    );
}
