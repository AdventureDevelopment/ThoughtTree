using Fluxor;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;

namespace ThoughtTree.Architecture.Rules.Dependencies.Beds
{
    internal sealed record Garden;

    internal sealed class StoreHolder : ComponentBase
    {
        [Inject]
        private IStore Store { get; set; } = default!;
    }

    internal sealed class DispatcherHolder : ComponentBase
    {
        [Inject]
        private IDispatcher Dispatcher { get; set; } = default!;
    }

    internal sealed class FeatureHolder : ComponentBase
    {
        [Inject]
        private IFeature<Garden> Feature { get; set; } = default!;
    }

    internal sealed class StoreFinder(IServiceProvider services)
    {
        public object Find() => services.GetRequiredService<IStore>();
    }

    internal sealed class StateReader(IState<Garden> state)
    {
        public Garden Read() => state.Value;
    }
}

namespace ThoughtTree.Architecture.Rules.Dependencies.Beds.Framework.Contracts
{
    internal interface IStateToRead
    {
        public IState<Garden> State { get; }
    }
}

namespace ThoughtTree.Architecture.Rules.Dependencies.Beds.Framework.Parts
{
    internal sealed class StoreKeeper(IStore store)
    {
        public Task StartAsync() => store.InitializeAsync();
    }
}
