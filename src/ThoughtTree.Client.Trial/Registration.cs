using Fluxor;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using ThoughtTree.Client.Trial.Adapters;
using ThoughtTree.Client.Trial.App.Core;
using ThoughtTree.Client.Trial.App.Parts.Logging;
using IFeature = ThoughtTree.Client.Trial.App.Core.IFeature;

namespace ThoughtTree.Client.Trial;

public static class Registration
{
    public static IServiceCollection AddTrial(this IServiceCollection services, IReadOnlyList<IFeature> features)
    {
        services.TryAddSingleton(TimeProvider.System);
        services.AddScoped<PageScript>();
        services.AddScoped<IPage, BrowserPage>();
        services.AddScoped<IKeyboardFocus, BrowserKeyboardFocus>();
        services.AddScoped<IClipboard, BrowserClipboard>();
        services.AddSingleton(new Fillings(features));
        services.AddLocalization();
        Type[] parts = [.. CoreParts.All, .. features.SelectMany(feature => feature.States.Concat(feature.Listeners))];
        return services.AddFluxor(options => options.ScanTypes(parts[0], parts[1..]));
    }
}
