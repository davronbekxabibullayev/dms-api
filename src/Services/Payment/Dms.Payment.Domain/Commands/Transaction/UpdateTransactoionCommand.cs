using Dms.Common.Abstractions.Mediator;
using Dms.Common.Enums;
using System.ComponentModel.DataAnnotations;

namespace Dms.Payment.Domain.Commands.Transaction
{
    public sealed record UpdateTransactionCommand([Required] Guid Id,
       Guid PatientId,
       double Amount,
       TransactionType Type) : ICommand<Guid>
    { }
}
