namespace Dms.Common.Contracts.Models
{
    public record DiagnoseToothDetailModel
    {
        public Guid Id { get; init; }
        public Guid ToothId { get; init; }
        public Guid DiagnoseId { get; init; }
    }
}
