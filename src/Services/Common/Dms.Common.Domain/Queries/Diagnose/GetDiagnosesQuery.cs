using Dms.Common.Abstractions.Mediator;
using Dms.Common.Contracts.Models;

namespace Dms.Common.Domain.Queries.Diagnose
{
    public sealed record GetDiagnosesQuery : IQuery<IEnumerable<DiagnoseModel>>
    {
    }
}
