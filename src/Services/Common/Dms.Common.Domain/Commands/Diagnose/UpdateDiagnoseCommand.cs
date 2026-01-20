using Dms.Common.Abstractions.Mediator;
using System.ComponentModel.DataAnnotations;

namespace Dms.Common.Domain.Commands.Diagnose
{
    public sealed record UpdateDiagnoseCommand : ICommand<Guid>
    {
        public Guid Id { get; init; }
        [Required]
        public string Name { get; init; }
        [Required]
        public string NameUz { get; init; }
        public string NameRu { get; init; }
        public string NameKa { get; init; }
        public string Code { get; init; }
        public string FullCode { get; init; }

    }
}
