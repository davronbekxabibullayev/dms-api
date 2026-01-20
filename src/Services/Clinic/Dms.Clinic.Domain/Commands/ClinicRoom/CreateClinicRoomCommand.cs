using Dms.Common.Abstractions.Mediator;
using System.Windows.Input;

namespace Dms.Clinic.Domain.Commands.ClinicRoom
{
    public sealed record CreateClinicRoomCommand(string Name,
                                                string NameKa,
                                                string NameRu,
                                                string NameUz,
                                                string Code) : ICommand<Guid>
    {
    }
}
