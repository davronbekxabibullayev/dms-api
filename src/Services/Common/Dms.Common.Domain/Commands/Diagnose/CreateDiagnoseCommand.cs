using Dms.Common.Abstractions.Mediator;
using System.ComponentModel.DataAnnotations;

namespace Dms.Common.Domain.Commands.Diagnose
{
    public sealed record CreateDiagnoseCommand : ICommand<Guid>
    {
        [Required]
        public string Name { get; init; }
        [Required]
        public string NameUz { get; init; }
        public string NameRu { get; init; }
        public string NameKa { get; init; }
        public Guid? ParentId { get; init; }
        public string Description { get; init; }
        public string Code { get; init; }
        public string FullCode { get; init; }
    }
}
