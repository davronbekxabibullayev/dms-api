using Dms.Common.Abstractions.Mediator;

namespace Dms.Payment.Domain.Commands.Invoice
{
    public sealed record DeleteInvoiceCommand(Guid Id) : ICommand<bool>
    {
    }
}
