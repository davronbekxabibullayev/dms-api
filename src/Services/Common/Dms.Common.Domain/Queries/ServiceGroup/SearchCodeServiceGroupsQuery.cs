using Dms.Common.Abstractions.Mediator;
using Dms.Common.Contracts.Models;

namespace Dms.Common.Domain.Queries.ServiceGroup
{
    public sealed record SearchCodeServiceGroupsQuery(string[] Codes) : IQuery<IEnumerable<ServiceGroupModel>>;
}
