using Dms.Common.Abstractions.Mediator;
using Dms.Common.Enums;

namespace Dms.Clinic.Domain.Commands.PatientAddress
{
    public sealed record UpdatPatientAddressCommand(Guid Id,
        Guid PatientId,
        Guid CityId,
        string AddressLine1,
        string AddressLine2,
        AddressType AddressType) : ICommand<Guid>;

}
