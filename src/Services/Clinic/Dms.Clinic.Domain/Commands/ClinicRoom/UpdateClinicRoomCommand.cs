using Dms.Common.Abstractions.Mediator;

namespace Dms.Clinic.Domain.Commands.ClinicRoom
{
    public sealed record UpdateClinicRoomCommand(Guid Id,
                                                string Name,
                                                string NameRu,
                                                string NameKa,
                                                string NameUz,
                                                string Code) : ICommand<Guid>
    {
    }
}
