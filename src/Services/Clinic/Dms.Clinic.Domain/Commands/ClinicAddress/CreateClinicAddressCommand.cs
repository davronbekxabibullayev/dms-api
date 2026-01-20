using Dms.Common.Abstractions.Mediator;
using Dms.Common.Enums;
using System.ComponentModel.DataAnnotations;

namespace Dms.Clinic.Domain.Commands.ClinicAddress
{
    public sealed record CreateClinicAddressCommand : ICommand<Guid>
    {

        [Required] public Guid ClinicId { get; init; }
        [Required] public Guid CityId { get; init; }
        [Required] public string Addressline1 { get; init; }
        public AddressType AddressType { get; init; }
        public string AddressLine2 { get; init; }
    }
}
