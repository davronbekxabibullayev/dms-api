using Dms.Common.Abstractions.Mediator;

namespace Dms.Clinic.Domain.Commands.Bank
{
    public sealed record DeleteBankCommand(Guid Id) : ICommand<bool>;
}
