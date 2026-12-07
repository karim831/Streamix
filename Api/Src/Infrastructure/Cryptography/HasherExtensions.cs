using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.Cryptography;

internal static class HasherExtensions
{
    public static IServiceCollection AddHasher<THasher, TOptions>(
        this IServiceCollection services,
        string sectionName)
        where THasher : class
        where TOptions : HasherOptions
    {
        services.AddOptions<TOptions>()
            .BindConfiguration(HasherOptions.SectionName)
            .BindConfiguration(sectionName)
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddSingleton<THasher>();

        return services;
    }
}