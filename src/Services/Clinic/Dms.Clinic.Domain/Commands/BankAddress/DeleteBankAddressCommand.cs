using Dms.Common.Abstractions.Mediator;

namespace Dms.Clinic.Domain.Commands.Bank
{
    public sealed record DeleteBankAddressCommand(Guid Id) : ICommand<bool>;
}
