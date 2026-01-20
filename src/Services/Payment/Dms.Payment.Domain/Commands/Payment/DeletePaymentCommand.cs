using Dms.Common.Abstractions.Mediator;

namespace Dms.Payment.Domain.Commands.Payment
{
    public sealed record DeletePaymentCommand(Guid Id) : ICommand<bool>
    {
    }
}
