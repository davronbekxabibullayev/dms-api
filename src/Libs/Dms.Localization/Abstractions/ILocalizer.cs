using Microsoft.Extensions.Localization;

namespace Dms.Localization.Abstractions
{
    public interface ILocalizer
    {
        string LanguageCode { get; }
        LocalizedString this[string name] { get; }
        LocalizedString Localize(string key);
    }
}
