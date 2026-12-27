using Contributions.App.General;
using Contributions.Domain;
using Fluxor;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace Contributions.PlantedFeatureKnowsFeature.Features.One
{
    public sealed class Feature
    {
        public object Makes() => new Two.Other();
    }
}

namespace Contributions.PlantedFeatureKnowsFeature.Features.Two
{
    public sealed class Other;
}

namespace Contributions.PlantedFeatureKnowsPart.Features.One
{
    public sealed class FeatureEffects(IState<Parts.Two.PartState> state)
    {
        private readonly IState<Parts.Two.PartState> state = state;

        public override string ToString() => this.state.ToString()!;
    }
}

namespace Contributions.PlantedFeatureKnowsPart.Parts.Two
{
    public sealed class PartState;
}

namespace Contributions.PlantedPartKnowsFeature.Parts.One
{
    public sealed class Part
    {
        public bool Asks(object other) => other is Features.Two.Feature;
    }
}

namespace Contributions.PlantedPartKnowsFeature.Features.Two
{
    public sealed class Feature;
}

namespace Contributions.PlantedPartKnowsPart.Parts.One
{
    public sealed class Part
    {
        public bool Asks(object other) => other is Two.OtherPart;
    }
}

namespace Contributions.PlantedPartKnowsPart.Parts.Two
{
    public sealed class OtherPart;
}

namespace Contributions.PlantedOutline.Features.Outline
{
    public sealed class PaneOutline(IEnumerable<IDecorations> looks)
    {
        private readonly IEnumerable<IDecorations> looks = looks;

        public override string ToString() => this.looks.ToString()!;
    }
}

namespace Contributions.PlantedDecorations.Parts.Decorations
{
    public sealed class DecorationsPart(IEnumerable<IViewSource> views)
    {
        private readonly IEnumerable<IViewSource> views = views;

        public override string ToString() => this.views.ToString()!;
    }
}

namespace Contributions.PlantedForm.General
{
    public sealed record FormOfADecoration(Features.Tags.TagName Tag);
}

namespace Contributions.PlantedForm.Features.Tags
{
    public sealed record TagName(string Value);
}

namespace Contributions.PlantedList
{
    public static class AppEntries
    {
        public static object All() => new Features.Tags.TagName("later");
    }
}

namespace Contributions.PlantedList.Features.Tags
{
    public sealed record TagName(string Value);
}

namespace Contributions.PlantedComponents
{
    public sealed class DrawingDecorator : IDecorator
    {
        public Looks? In(PaneId pane) => null;
    }

    public sealed record LivingView(IState<TreeState> State) : View
    {
        public override ViewRows Of(ViewRows rows, Tree tree) => rows;
    }

    public sealed class FetchingRow : ComponentBase
    {
        [Inject]
        public TreeStore Tree { get; set; } = default!;
    }

    public sealed class TwoStates : ComponentBase
    {
        [Inject]
        public IState<string> One { get; set; } = default!;

        [Inject]
        public IStateSelection<string, int> Two { get; set; } = default!;
    }
}

namespace Contributions.PlantedSlice
{
    public static class ReachingReducers
    {
        public static void Write(TreeStore tree) => tree.Write([]);
    }

    public static class ForgetfulReducers
    {
        public static TreeState On(TreeState state, KeyboardLost lost) => state;
    }

    public sealed class ForgetfulEffects
    {
        public Task Handle(KeyboardLost lost, IDispatcher dispatcher) => Task.CompletedTask;
    }
}

namespace Contributions.PlantedOpener
{
    public sealed class NeverCloses : IOpenThings
    {
        public IEnumerable<OpenThing> Open => [];
    }
}

namespace Contributions.PlantedLine.Core.Writing
{
    public sealed class LineThatKnowsItsOpener
    {
        public object Asks() => new Features.Outline.Outline();
    }
}

namespace Contributions.PlantedLine.Features.Outline
{
    public sealed class Outline;
}

namespace Contributions.PlantedWriter.Features.Search
{
    public sealed class SearchThatWrites
    {
        public object Opens() => new App.Core.Writing.LinesState([]);
    }
}

namespace Contributions.PlantedPanes.Parts.Panes
{
    public sealed class TooEarlyPanes : ComponentBase
    {
        [Inject]
        public IState<string> Active { get; set; } = default!;
    }
}

namespace Contributions.PlantedBrowser.Features.One
{
    public sealed class BrowserRow : ComponentBase
    {
        [Inject]
        public IJSRuntime Js { get; set; } = default!;
    }
}

namespace Contributions.PlantedPile
{
    public sealed record SecondPile(System.Collections.Immutable.ImmutableDictionary<PaneId, System.Collections.Immutable.ImmutableList<Page>> Pages);

    public sealed class SecondPileFeature : Feature<SecondPile>
    {
        public override string GetName() => "second-pile";

        protected override SecondPile GetInitialState() => new(System.Collections.Immutable.ImmutableDictionary<PaneId, System.Collections.Immutable.ImmutableList<Page>>.Empty);
    }

    public sealed class WritingRow : ComponentBase
    {
        [Inject]
        public App.Core.Writing.LineKeeper Keeper { get; set; } = default!;
    }
}

namespace Contributions.PlantedSorting.Core
{
    public sealed class LineThatFollows
    {
        public bool Began(object happened) => happened is App.Features.MultiSelect.TickingBegan;
    }
}
