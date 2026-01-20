using Dms.Common.Entities;
using Dms.Common.Enums;

namespace Dms.Common.Domain.Entities
{
    public class Tooth : Entity, IDeletable
    {
        public string Name { get; set; }
        public string Code { get; set; }
        public ToothType Type { get; set; }
        public ToothRank Rank { get; set; }
        public ToothLocation Location { get; set; }
        public bool IsDeleted { get; set; }
        public string DefaultImageUrl { get; set; }
    }
}
