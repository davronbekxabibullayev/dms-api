using Dms.Common.Abstractions.Mediator;
using Dms.Common.Contracts.Models;

namespace Dms.Common.Domain.Queries.Profession
{
    public sealed record SearchCodeProfessionsQuery(string[] Codes) : IQuery<IEnumerable<ProfessionModel>>
    {
    }
}
