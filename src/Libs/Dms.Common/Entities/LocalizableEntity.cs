namespace Dms.Common.Entities
{
    public abstract class LocalizableEntity : Entity, ILocalizableEntity
    {
        public string Name { get; set; }
        public string NameUz { get; set; }
        public string NameRu { get; set; }
        public string NameKa { get; set; }
    }
}
