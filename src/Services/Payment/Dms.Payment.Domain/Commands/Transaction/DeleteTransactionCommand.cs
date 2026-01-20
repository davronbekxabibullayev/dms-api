using Dms.Common.Abstractions.Mediator;

namespace Dms.Payment.Domain.Commands.Transaction
{
    public sealed record DeleteTransactionCommand(Guid Id) : ICommand<bool>
    {
    }
}
