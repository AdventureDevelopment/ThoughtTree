using Fluxor;
using Fluxor.DependencyInjection;
using Microsoft.Extensions.DependencyInjection;
using ThoughtTree.Client.App.Framework.Contracts;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Framework.Parts;

public static class FeatureStatesSetup
{
    private static readonly Type NoState = typeof(FeatureStatesSetup);

    public static IServiceCollection AddFeatureStates(this IServiceCollection services, Action<IFeatureStates> features) =>
        services
            .AddSingleton<IEventLogFollower, FeatureStates>()
            .AddFluxor(options => features(new StatesInFluxor(services, options.WithLifetime(StoreLifetime.Singleton).ScanTypes(NoState))));

    private sealed class StatesInFluxor : IFeatureStates
    {
        private readonly IServiceCollection services;
        private readonly FluxorOptions options;

        public StatesInFluxor(IServiceCollection services, FluxorOptions options)
        {
            this.services = services;
            this.options = options;
        }

        public void Keep<TState>(TState empty, Func<TState, DomainEvent, TState> after)
            where TState : class
        {
            this.services.AddSingleton(new StateRule<TState>(empty, after));
            this.options.ScanTypes(typeof(KeptState<TState>));
        }
    }
}
