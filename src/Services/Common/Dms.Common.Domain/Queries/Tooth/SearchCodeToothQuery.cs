using Dms.Common.Abstractions.Mediator;
using Dms.Common.Contracts.Models;

namespace Dms.Common.Domain.Queries.Tooth
{
    public sealed record SearchCodeToothQuery(string[] Codes) : IQuery<IEnumerable<ToothModel>>
    {
    }
}
