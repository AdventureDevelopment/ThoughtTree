using Fluxor;
using LineSpike.App.C.Writing;
using LineSpike.App.General;
using LineSpike.Domain;

namespace LineSpike.App.C.Focus;

public sealed record FocusOpened(ItemId Item) : IEvent;

public sealed record FocusLeft : IEvent;

public sealed record RenameHeading;

public sealed record HeadingLineChanged(HeldLine? Line) : IEvent;

public sealed record FocusState(ItemId? Item, HeldLine? Line);

public sealed class FocusFeature : Feature<FocusState>
{
    public override string GetName() => "focus";

    protected override FocusState GetInitialState() => new(null, null);
}

public static class FocusReducers
{
    [ReducerMethod]
    public static FocusState On(FocusState state, FocusOpened opened) => state with { Item = opened.Item };

    [ReducerMethod(typeof(FocusLeft))]
    public static FocusState OnLeft(FocusState state) => state with { Item = null };

    [ReducerMethod]
    public static FocusState On(FocusState state, HeadingLineChanged changed) => state with { Line = changed.Line };

    [ReducerMethod]
    public static FocusState On(FocusState state, Rehydrated device) => state with { Line = HeldLine.From(device, FocusKept.Key) };
}

public sealed class FocusEffects(IState<FocusState> focus, FocusDisplay display, LineWriting writing, TreeStore tree)
{
    private readonly IState<FocusState> focus = focus;
    private readonly FocusDisplay display = display;
    private readonly LineWriting writing = writing;
    private readonly TreeStore tree = tree;

    [EffectMethod(typeof(RenameHeading))]
    public Task HandleRename(IDispatcher dispatcher)
    {
        var item = this.tree.Tree.Find(this.display.Item!.Value)!;
        var line = Line.Renaming(item, new LineRules(EnterMeans.End, EscapeMeans.Forget, Moving.Fixed, null));
        dispatcher.Dispatch(new HeadingLineChanged(new HeldLine(line, Standing.Written)));
        dispatcher.Dispatch(new WritingBegan(line.Item, Opening.Instead));
        return Task.CompletedTask;
    }

    [EffectMethod]
    public Task Handle(IEvent happened, IDispatcher dispatcher)
    {
        var line = this.focus.Value.Line;
        var after = this.writing.After(line, happened);
        if (after != line)
        {
            dispatcher.Dispatch(new HeadingLineChanged(after));
        }

        return Task.CompletedTask;
    }
}

public sealed class FocusKept(IState<FocusState> focus) : IKept, IWriter
{
    public const string Key = "heading-line";

    private readonly IState<FocusState> focus = focus;

    public string Name => Key;

    public string Now => HeldLine.ToKeep(this.focus.Value.Line);

    public bool IsWriting => this.focus.Value.Line is not null;
}

/// The focused item is gone when the tree no longer shows it, but not while its title is written.
public sealed class FocusDisplay(IState<FocusState> focus, TreeStore tree) : IHome
{
    private readonly IState<FocusState> focus = focus;
    private readonly TreeStore tree = tree;

    public ItemId? Item => this.focus.Value.Item is { } item && (this.tree.Tree.Shows(item) || this.focus.Value.Line is not null) ? item : null;

    public string? Heading => this.Item is { } item ? this.tree.Tree.Find(item)?.Title : null;
}
