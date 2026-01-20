using Dms.Localization.Abstractions;
using Microsoft.Extensions.Localization;

namespace Dms.Localization.Services
{
    internal sealed class Localizer : ILocalizer
    {
        private readonly ILanguageResolver _languageResolver;

        private readonly IStringLocalizer _localizer;

        public string LanguageCode => _languageResolver.GetLanguageCode();

        public LocalizedString this[string name] => _localizer[name];

        public Localizer(ILanguageResolver languageResolver, IStringLocalizerFactory factory, Options.LocalizationOptions options)
        {
            _languageResolver = languageResolver;
            _localizer = factory.Create(options.ResosurceSource);
        }

        public LocalizedString Localize(string key)
        {
            return _localizer[key];
        }
    }
}
