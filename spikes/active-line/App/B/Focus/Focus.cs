using Fluxor;
using LineSpike.App.B.Lines;
using LineSpike.App.General;
using LineSpike.Domain;

namespace LineSpike.App.B.Focus;

public sealed record FocusOpened(ItemId Item) : IEvent;

public sealed record FocusLeft : IEvent;

public sealed record RenameHeading;

public sealed record FocusState(ItemId? Item);

public sealed class FocusFeature : Feature<FocusState>
{
    public override string GetName() => "focus";

    protected override FocusState GetInitialState() => new((ItemId?)null);
}

public static class FocusReducers
{
    [ReducerMethod]
    public static FocusState On(FocusState state, FocusOpened opened) => new(opened.Item);

    [ReducerMethod(typeof(FocusLeft))]
    public static FocusState OnLeft(FocusState state) => new((ItemId?)null);
}

public sealed class FocusEffects(FocusDisplay display, TreeStore tree)
{
    private readonly FocusDisplay display = display;
    private readonly TreeStore tree = tree;

    [EffectMethod(typeof(RenameHeading))]
    public Task Handle(IDispatcher dispatcher)
    {
        var item = this.tree.Tree.Find(this.display.Item!.Value)!;
        var line = Line.Renaming(item, new LineRules(EnterMeans.End, EscapeMeans.Forget, Moving.Fixed, null));
        dispatcher.Dispatch(new OpenLine(new OpenedLine(FocusDisplay.Opener, line), Opening.Instead));
        return Task.CompletedTask;
    }
}

/// The focused item is gone when the tree no longer shows it, but not while its title is written.
public sealed class FocusDisplay(IState<FocusState> focus, IState<LinesState> lines, TreeStore tree) : IHome
{
    public static readonly Opener Opener = new("focus");

    private readonly IState<FocusState> focus = focus;
    private readonly IState<LinesState> lines = lines;
    private readonly TreeStore tree = tree;

    public ItemId? Item => this.focus.Value.Item is { } item && (this.tree.Tree.Shows(item) || this.lines.Value.Of(Opener) is not null) ? item : null;

    public string? Heading => this.Item is { } item ? this.tree.Tree.Find(item)?.Title : null;
}
