using Dms.Common.Contracts.Extensions;

namespace Dms.Common.Contracts.Models
{
    public record DiagnoseModel : Localizable
    {
        public Guid Id { get; init; }
        public string Description { get; init; }
        public string DisplayName => this.GetDisplayName();
        public string Code { get; init; }
        public string FullCode { get; init; }
        public bool Actual { get; init; }
        public int Status { get; init; }
        public Guid? ParentId { get; init; }
    }
}
