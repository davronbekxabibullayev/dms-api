using Dms.Common.Abstractions.Mediator;
using Dms.Common.Enums;
using System.ComponentModel.DataAnnotations;

namespace Dms.Payment.Domain.Commands.Transaction
{
    public sealed record CreateTransactionCommand([Required] Guid PatientId,
        [Required] double Amount,
        [Required] TransactionType Type) : ICommand<Guid>
    { }
}
