using Dms.Common.Abstractions.Mediator;

namespace Dms.Clinic.Domain.Commands.Partner
{
    public sealed record DeletePartnerCommand(Guid Id) : ICommand<bool>;
}
