using Dms.Common.Abstractions.Mediator;
using Dms.Common.Contracts.Models;

namespace Dms.Common.Domain.Queries.Diagnose
{
    public sealed record SearchDiagnosesQuery(string Name) : IQuery<IEnumerable<DiagnoseModel>>
    {
    }
}
