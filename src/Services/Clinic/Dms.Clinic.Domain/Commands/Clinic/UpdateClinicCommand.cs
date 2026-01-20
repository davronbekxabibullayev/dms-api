using Dms.Common.Abstractions.Mediator;

namespace Dms.Clinic.Domain.Commands.Clinic
{
    public sealed record UpdateClinicCommand(
        Guid Id,
        string Name,
        string LogoUrl,
        string MFI,
        string OKED,
        string OKONX,
        string INN,
        Guid? ParentId) : ICommand<Guid>;
}
