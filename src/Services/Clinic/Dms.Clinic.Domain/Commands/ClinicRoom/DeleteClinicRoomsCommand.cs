using Dms.Common.Abstractions.Mediator;
using Dms.Common.Models;
using System.Windows.Input;

namespace Dms.Clinic.Domain.Commands.ClinicRoom
{
    public sealed record DeleteClinicRoomsCommand(Guid[] Ids) : ICommand<ApiResult<bool>>
    {
    }
}
