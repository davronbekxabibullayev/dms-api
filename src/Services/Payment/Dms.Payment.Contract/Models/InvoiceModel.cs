using Dms.Common.Enums;

namespace Dms.Payment.Contract.Models
{
    public sealed record InvoiceModel(
        Guid ReceptId,
        DateTimeOffset Date,
        double Price,
        double EmployeeId,
        double Discont,
        TermType DiscontType,
        double TotalPrice
    );
}
