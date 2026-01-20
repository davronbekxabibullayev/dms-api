using Dms.Common.Abstractions.Mediator;
using Dms.Common.Contracts.Models;

namespace Dms.Common.Domain.Queries.Profession
{
    public sealed record GetProfessionQuery(Guid Id) : IQuery<ProfessionModel>
    {
    }
}
