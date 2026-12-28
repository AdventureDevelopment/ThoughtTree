using Fluxor;
using Microsoft.Extensions.DependencyInjection;
using ThoughtTree.Client.App.Parts.Message;

namespace ThoughtTree.Client.App;

public static class AppStoreSetup
{
    public static IServiceCollection AddAppStore(this IServiceCollection services) => services
        .AddFluxor(options => options.WithLifetime(StoreLifetime.Singleton).ScanTypes(typeof(ShownMessageSlice)))
        .AddSingleton(provider => new MessageDisplay(provider.GetRequiredService<IState<ShownMessage>>()));
}
