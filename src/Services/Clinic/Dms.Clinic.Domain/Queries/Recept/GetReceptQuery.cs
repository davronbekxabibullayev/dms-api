using Dms.Clinic.Contracts.Models;
using Dms.Common.Abstractions.Mediator;

namespace Dms.Clinic.Domain.Queries.Recept
{
    public sealed record GetReceptQuery(Guid Id) : IQuery<ReceptModel>;
}
