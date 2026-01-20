using Dms.Clinic.Contracts.Models;
using Dms.Common.Abstractions.Mediator;

namespace Dms.Clinic.Domain.Commands.Clinic
{
    public sealed record CreateClinicWithAddressCommand(string Name,
                                                        string? Logo,
                                                        string Mfi,
                                                        string Oked,
                                                        string Okonx,
                                                        string Inn,
                                                        Guid? ParentId,
                                                        AddressModel Address,
                                                        Guid CityId
                                                         ) : ICommand<Guid>
    {
    }
}
