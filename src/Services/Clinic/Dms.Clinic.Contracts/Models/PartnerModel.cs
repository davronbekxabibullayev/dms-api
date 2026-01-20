using Dms.Common.Enums;

namespace Dms.Clinic.Contracts.Models
{
    public record PartnerModel(Guid Id, string FullName, TermType TermType, string ShortName, double TermValue);
}
