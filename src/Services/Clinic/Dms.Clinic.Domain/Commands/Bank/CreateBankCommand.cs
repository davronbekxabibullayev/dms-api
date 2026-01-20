using Dms.Common.Abstractions.Mediator;

namespace Dms.Clinic.Domain.Commands.Bank
{
    public sealed record CreateBankCommand(string Name,
                                            string MFI,
                                            string OKED,
                                            string OKONX,
                                            string INN) : ICommand<Guid>;
}
