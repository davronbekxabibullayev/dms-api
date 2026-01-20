
using Dms.Clinic.Contracts.Models;
using Dms.Common.Abstractions.Mediator;
namespace Dms.Clinic.Domain.Queries.Patient
{
    public sealed record GetAllPatientByIsDeletedQuery() : IQuery<IEnumerable<FullEmployeeModel>>;
}
