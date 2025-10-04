using Microsoft.Extensions.DependencyInjection;

namespace LocalizationApp
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddCustomLocalization(this IServiceCollection services)
        {
            services.AddLocalization(options => options.ResourcesPath = "Resources");
            services.AddScoped<ILocalizationService, LocalizationService>();

            return services;
        }
    }
}
