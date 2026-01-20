using Dms.Common.Contracts.Models;

namespace Dms.Common.Contracts.Requests.ServiceGroup
{
    public record CreateServiceGroupRequest(string Code, ICollection<Guid> DentalServiceIds) : Localizable
    {

    };

}
