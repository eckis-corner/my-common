using Microsoft.Extensions.DependencyInjection;

namespace MyCommon.Ui;

public static class ServiceCollectionExtensions
{
    /// <summary>Dienste von MyCommon.Ui: <see cref="CatalogText"/>. MudBlazor richtet die App selbst ein.</summary>
    public static IServiceCollection AddMyCommonUi(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        services.AddSingleton<CatalogText>();
        return services;
    }
}
