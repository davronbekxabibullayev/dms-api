using Dms.Common.Entities;

namespace Dms.Common.Domain.Entities
{
    public class Profession : LocalizableEntity, IDeletable
    {
        public Profession()
        {
            Specializations = new HashSet<Specialization>();
        }
        public string Code { get; set; }
        public bool IsDeleted { get; set; }
        public virtual ICollection<Specialization> Specializations { get; set; }
    }
}
