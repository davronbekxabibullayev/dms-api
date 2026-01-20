using Dms.Clinic.Contracts.Models;
using Dms.Common.Abstractions.Mediator;

namespace Dms.Clinic.Domain.Commands.ClinicBank
{
    public sealed record GetAllClinicBank : IQuery<IEnumerable<ClinicBankModel>>;
}
