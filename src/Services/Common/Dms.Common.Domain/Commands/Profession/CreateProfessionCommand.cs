using Dms.Common.Abstractions.Mediator;
using System.ComponentModel.DataAnnotations;

namespace Dms.Common.Domain.Commands.Profession
{
    public sealed record CreateProfessionCommand(string Name, string NameKa,
        string NameUz, string NameRu, [Required] string Code) : ICommand<Guid>;
}
