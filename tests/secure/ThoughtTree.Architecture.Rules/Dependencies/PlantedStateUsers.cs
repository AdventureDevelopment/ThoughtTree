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

    internal sealed class StoreFinder
    {
        private readonly IServiceProvider services;

        public StoreFinder(IServiceProvider services) => this.services = services;

        public object Find() => this.services.GetRequiredService<IStore>();
    }

    internal sealed class StateReader
    {
        private readonly IState<Garden> state;

        public StateReader(IState<Garden> state) => this.state = state;

        public Garden Read() => this.state.Value;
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
    internal sealed class StoreKeeper
    {
        private readonly IStore store;

        public StoreKeeper(IStore store) => this.store = store;

        public Task StartAsync() => this.store.InitializeAsync();
    }
}
