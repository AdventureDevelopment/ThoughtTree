using Fluxor;
using Fluxor.Blazor.Web;
using Fluxor.Blazor.Web.Components;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Localization;

namespace ThoughtTree.Architecture.Rules.Dependencies.Beds
{
    internal sealed record Garden;

    internal sealed record Fence;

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

    internal sealed class TextReader : ComponentBase
    {
        [Inject]
        private IStringLocalizer<Garden> Texts { get; set; } = default!;
    }

    internal sealed class HandedByTheConstructor : ComponentBase
    {
        private readonly TimeProvider time;

        public HandedByTheConstructor(TimeProvider time) => this.time = time;

        public override string ToString() => $"{this.time}";
    }

    internal sealed class ProviderOwner : OwningComponentBase;

    internal sealed class MarkedReader : FluxorComponent
    {
        [Inject]
        private IState<Garden> State { get; set; } = default!;
    }

    internal sealed class ReaderOfTwoStates : FluxorComponent
    {
        [Inject]
        private IState<Garden> State { get; set; } = default!;

        [Inject]
        private IState<Fence> Other { get; set; } = default!;
    }

    internal sealed class EventKeeper : FluxorComponent
    {
        public object? Kept { get; private set; }

        protected override void OnInitialized()
        {
            base.OnInitialized();
            this.SubscribeToAction<Garden>(happened => this.Kept = happened);
        }
    }

    internal sealed class MarkedLayout : FluxorLayout;

    internal sealed class StarterOfTheStore : ComponentBase
    {
        protected override void BuildRenderTree(RenderTreeBuilder builder)
        {
            builder.OpenComponent<StoreInitializer>(0);
            builder.CloseComponent();
        }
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
