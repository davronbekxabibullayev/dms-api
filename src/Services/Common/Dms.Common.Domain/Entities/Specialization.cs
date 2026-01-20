using Dms.Common.Entities;
namespace Dms.Common.Domain.Entities
{
    public class Specialization : LocalizableEntity, IDeletable
    {
        public string Code { get; set; }
        public bool IsDeleted { get; set; }
        public Guid ProfessionId { get; set; }
        public Profession Profession { get; set; }
    }
}
