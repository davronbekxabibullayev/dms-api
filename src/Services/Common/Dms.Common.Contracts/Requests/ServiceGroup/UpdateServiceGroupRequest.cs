using Dms.Common.Contracts.Models;

namespace Dms.Common.Contracts.Requests.ServiceGroup
{
    public record UpdateServiceGroupRequest(Guid Id, string Code, ICollection<Guid> DentalServiceIds) : Localizable;
}
