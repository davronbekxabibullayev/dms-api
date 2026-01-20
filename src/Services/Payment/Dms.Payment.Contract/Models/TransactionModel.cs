using Dms.Common.Enums;

namespace Dms.Payment.Contract.Models
{
    public sealed record TransactionModel(Guid PatientId, double Amount, TransactionType Type);
}
