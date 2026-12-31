using ThoughtTree.Client.App.Export;
using ThoughtTree.Client.App.Framework.Contracts;

namespace ThoughtTree.Client;

public static class Features
{
    public static void AddFeatures(this IServiceCollection services)
    {
        services.AddProjection<ExportProjection>();
    }

    private static void AddProjection<TProjection>(this IServiceCollection services)
        where TProjection : class, IFeatureProjection
    {
        services.AddSingleton<TProjection>();
        services.AddTransient<IFeatureProjection>(provider => provider.GetRequiredService<TProjection>());
    }
}
