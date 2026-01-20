using Dms.Common.Abstractions.Mediator;
using Dms.Common.Enums;
using System.ComponentModel.DataAnnotations;

namespace Dms.Clinic.Domain.Commands.Bank
{
    public sealed record CreateBankAddressCommand : ICommand<Guid>
    {
        [Required] public Guid BankId { get; init; }
        [Required] public Guid CityId { get; init; }
        [Required] public string AddressLine1 { get; init; }
        public AddressType AddressType { get; init; }
        public string AddressLine2 { get; init; }
    }
}
