using Dms.Common.Abstractions.Mediator;

namespace Dms.Clinic.Domain.Commands.ClinicRoom
{
    public sealed record DeleteClinicRoomCommand(Guid Id) :ICommand<bool>
    {
    }
}
