using Dms.Clinic.Contracts.Models;
using Dms.Common.Abstractions.Mediator;

namespace Dms.Clinic.Domain.Commands.ClinicBank
{
    public sealed record GetClinicBank(Guid Id) : IQuery<ClinicBankModel>;
}
