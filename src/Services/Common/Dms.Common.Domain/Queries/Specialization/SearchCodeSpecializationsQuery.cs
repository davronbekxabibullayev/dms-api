using Dms.Common.Abstractions.Mediator;
using Dms.Common.Contracts.Models;

namespace Dms.Common.Domain.Queries.Specialization
{
    public sealed record SearchCodeSpecializationsQuery(string[] Codes) : IQuery<IEnumerable<SpecializationModel>>
    {
    }
}
