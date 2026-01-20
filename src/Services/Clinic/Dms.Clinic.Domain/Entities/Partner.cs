using Dms.Common.Entities;
using Dms.Common.Enums;

namespace Dms.Clinic.Domain.Entities
{
    public class Partner : Entity, IDeletable
    {
        public string FullName { get; set; }
        public TermType TermType { get; set; }
        public string ShortName { get; set; }
        public double TermValue { get; set; }
        public bool IsDeleted { get; set; }
    }
}
