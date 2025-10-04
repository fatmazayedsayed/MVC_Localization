using Microsoft.Extensions.Localization;

namespace LocalizationApp
{
    public class LocalizationService : ILocalizationService
    {
        private readonly IStringLocalizer<SharedResources> _localizer;

        public LocalizationService(IStringLocalizer<SharedResources> localizer)
        {
            _localizer = localizer;
        }

        public string GetLocalizedString(string key)
        {
            return _localizer[key];
        }

        public LocalizedString this[string key] => _localizer[key];
    }
}
