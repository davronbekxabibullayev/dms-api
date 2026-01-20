using Dms.Common.Abstractions.Mediator;
using Dms.Common.Enums;

namespace Dms.Clinic.Domain.Commands.ClinicAddress
{
    public sealed record UpdateClinicAddressCommand : ICommand<Guid>
    {
        public Guid Id { get; init; }
        public Guid ClinicId { get; init; }
        public Guid CityId { get; init; }
        public string AddressLine1 { get; init; }
        public string AddressLine2 { get; init; }
        public AddressType AddressType { get; init; }
    }
}
