using Dms.Common.Abstractions.Mediator;
using Dms.Common.Enums;

namespace Dms.Clinic.Domain.Commands.Partner
{
    public sealed record UpdatePartnerCommand(Guid Id,
        string FullName,
        TermType TermType,
        string ShortName,
        double TermValue) : ICommand<Guid>;
}
