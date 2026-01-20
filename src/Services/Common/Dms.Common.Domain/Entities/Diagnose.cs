using Dms.Common.Entities;

namespace Dms.Common.Domain.Entities
{
    public class Diagnose : LocalizableEntity, IDeletable
    {
        public Diagnose()
        {
            Children = new HashSet<Diagnose>();
        }
        public string Code { get; set; }
        public string FullCode { get; set; }
        public bool Actual { get; set; }
        public int Status { get; set; }
        public Guid? ParentId { get; set; }
        public string Description { get; set; }
        public virtual Diagnose Parent { get; set; }
        public virtual ICollection<Diagnose> Children { get; set; }
        public bool IsDeleted { get; set; }
    }
}
