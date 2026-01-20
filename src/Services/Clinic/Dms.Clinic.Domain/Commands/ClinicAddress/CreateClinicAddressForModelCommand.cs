using Dms.Common.Abstractions.Mediator;
using Dms.Common.Enums;

namespace Dms.Clinic.Domain.Commands.ClinicAddress
{
    public sealed record CreateClinicAddressForModelCommand(Guid ClinicId,
                                                            Guid CityId,
                                                            string AddressLine1,
                                                            string AddressLine2,
                                                            AddressType AddressType):ICommand<Guid>
    {
    }
}
