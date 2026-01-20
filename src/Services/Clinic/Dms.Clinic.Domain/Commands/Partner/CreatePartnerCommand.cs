using Dms.Common.Abstractions.Mediator;
using Dms.Common.Enums;

namespace Dms.Clinic.Domain.Commands.Partner
{
    public sealed record CreatePartnerCommand(string FullName,
        TermType TermType,
        string ShortName,
        double TermValue,
        bool IsDeleted) : ICommand<Guid>;
}
