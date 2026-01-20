using Dms.Common.Abstractions.Mediator;

namespace Dms.Clinic.Domain.Commands.Bank
{
    public sealed record UpdateBankCommand : ICommand<Guid>
    {
        public Guid Id { get; init; }
        public string Name { get; init; }
        public string MFI { get; init; }
        public string OKED { get; init; }
        public string OKONX { get; init; }
        public string INN { get; init; }
    }
}
