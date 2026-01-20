using Dms.Common.Abstractions.Mediator;

namespace Dms.Common.Domain.Commands.Tooth
{
    public sealed record DeleteToothCommand(Guid Id) : ICommand<bool>
    {
    }
}
