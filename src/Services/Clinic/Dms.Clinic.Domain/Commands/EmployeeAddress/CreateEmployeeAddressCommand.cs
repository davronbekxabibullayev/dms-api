using Dms.Common.Abstractions.Mediator;
using Dms.Common.Enums;
using System.ComponentModel.DataAnnotations;

namespace Dms.Clinic.Domain.Commands.EmployeeAddress
{
    public record CreateEmployeeAddressCommand : ICommand<Guid>
    {
        [Required] public Guid EmployeeId { get; init; }
        [Required] public Guid CityId { get; init; }
        [Required] public string AddressLine1 { get; init; }
        public string AddressLine2 { get; init; }
        public AddressType AddressType { get; init; }
    }
}
