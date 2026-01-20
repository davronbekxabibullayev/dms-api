using Dms.Clinic.Contracts.Models;
using Dms.Common.Abstractions.Mediator;

namespace Dms.Clinic.Domain.Queries.ClinicRoom
{
    public sealed record GetClinicRoomQuery(Guid Id) : IQuery<ClinicRoomModel>
    {
    }
}
