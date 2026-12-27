using System.Collections.Immutable;
using Contributions.App.General;
using Contributions.Domain;
using Fluxor;

namespace Contributions.App.Features.SavedViews;

public sealed record SavedViewToggled(PaneId Pane) : IEvent;

/// The panes that show the one pretend saved view.
public sealed record SavedViewsState(ImmutableHashSet<PaneId> Shown);

public sealed class SavedViewsFeature : Feature<SavedViewsState>
{
    public override string GetName() => "saved-views";

    protected override SavedViewsState GetInitialState() => new([]);
}

public static class SavedViewsReducers
{
    [ReducerMethod]
    public static SavedViewsState On(SavedViewsState state, SavedViewToggled toggled) => new(state.Shown.Contains(toggled.Pane) ? state.Shown.Remove(toggled.Pane) : state.Shown.Add(toggled.Pane));
}

public sealed class SavedViewsEffects(IState<SavedViewsState> state)
{
    private readonly IState<SavedViewsState> state = state;

    [EffectMethod]
    public Task On(BackFor back, IDispatcher dispatcher)
    {
        foreach (var pane in this.state.Value.Shown.Where(pane => OpenSavedViews.NameIn(pane) == back.Name))
        {
            dispatcher.Dispatch(new SavedViewToggled(pane));
        }

        return Task.CompletedTask;
    }
}

public sealed class OpenSavedViews(IState<SavedViewsState> state) : IOpenThings
{
    private readonly IState<SavedViewsState> state = state;

    public IEnumerable<OpenThing> Open => this.state.Value.Shown.Select(pane => new OpenThing(NameIn(pane), pane));

    public static OpenedName NameIn(PaneId pane) => new($"view {pane}");
}

/// The query: titles with an "e". It keeps for itself what is collapsed.
public sealed record SavedView(string Letter) : View
{
    public override ViewRows Of(ViewRows rows, Tree tree) =>
        rows.OnlyWithAncestors(item => tree.Find(item)!.Title.Contains(this.Letter)) with { Folds = new($"saved {this.Letter}", FoldsLast.Kept) };
}

public sealed class SavedViewsShown(IState<SavedViewsState> state) : IViewSource
{
    private readonly IState<SavedViewsState> state = state;

    public View? For(PaneId pane) => this.state.Value.Shown.Contains(pane) ? new SavedView("e") : null;
}

public sealed class SavedViewOffer : ICommandOffer
{
    public string Name => "saved-view";

    public string Text => "With an e";

    public Reach Reach => Reach.OneItem;

    public bool IsAvailable(Target target, Tree tree) => true;

    public object For(Target target) => new SavedViewToggled(target.Pane);
}

public sealed class SavedViewsEntry : IEntry
{
    public string Name => "saved-views";

    public void Register(Registry registry) => registry
        .Hears(typeof(SavedViewsFeature), typeof(SavedViewsReducers), typeof(SavedViewsEffects))
        .Brings<IOpenThings, OpenSavedViews>()
        .Shows<SavedViewsShown>()
        .Offers<SavedViewOffer>();
}
