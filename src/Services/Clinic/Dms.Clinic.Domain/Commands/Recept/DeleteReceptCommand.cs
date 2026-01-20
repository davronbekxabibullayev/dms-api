using Dms.Common.Abstractions.Mediator;

namespace Dms.Clinic.Domain.Commands.Recept
{
    public sealed record DeleteReceptCommand(Guid Id) : ICommand<bool>;
}
