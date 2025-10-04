using Microsoft.Extensions.Localization;

namespace LocalizationApp
{
    public interface ILocalizationService
    {
        string GetLocalizedString(string key);
        LocalizedString this[string key] { get; }
    }
}
