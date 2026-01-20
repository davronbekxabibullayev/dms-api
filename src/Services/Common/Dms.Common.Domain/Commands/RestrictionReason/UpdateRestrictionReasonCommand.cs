using Dms.Common.Abstractions.Mediator;

namespace Dms.Common.Domain.Commands.RestrictionReason
{
    public record UpdateRestrictionReasonCommand(Guid Id, string Name,
                                                string NameUz, string NameKa,
                                                string NameRu, string Code) : ICommand<Guid>;
}
