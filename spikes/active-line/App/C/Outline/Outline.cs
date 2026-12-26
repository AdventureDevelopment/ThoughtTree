using Fluxor;
using LineSpike.App.C.Writing;
using LineSpike.App.General;
using LineSpike.Domain;

namespace LineSpike.App.C.Outline;

public sealed record RenameHere(ItemId Item);

public sealed record NewLineBelow(ItemId Item);

public sealed record OutlineLineChanged(HeldLine? Line) : IEvent;

public sealed record OutlineState(HeldLine? Line);

public sealed class OutlineFeature : Feature<OutlineState>
{
    public override string GetName() => "outline";

    protected override OutlineState GetInitialState() => new((HeldLine?)null);
}

public static class OutlineReducers
{
    [ReducerMethod]
    public static OutlineState On(OutlineState state, OutlineLineChanged changed) => new(changed.Line);

    [ReducerMethod]
    public static OutlineState On(OutlineState state, Rehydrated device) => new(HeldLine.From(device, OutlineKept.Key));
}

public sealed class OutlineEffects(IState<OutlineState> outline, LineWriting writing, TreeStore tree, INames names, IEnumerable<IHome> home)
{
    private readonly IState<OutlineState> outline = outline;
    private readonly LineWriting writing = writing;
    private readonly TreeStore tree = tree;
    private readonly INames names = names;
    private readonly IEnumerable<IHome> home = home;

    private LineRules Rules => new(EnterMeans.NextLine, EscapeMeans.Forget, Moving.Free, this.home.SingleOrDefault()?.Item);

    [EffectMethod]
    public Task Handle(RenameHere command, IDispatcher dispatcher) =>
        this.Open(Line.Renaming(this.tree.Tree.Find(command.Item)!, this.Rules), dispatcher);

    [EffectMethod]
    public Task Handle(NewLineBelow command, IDispatcher dispatcher) =>
        this.Open(Line.NewAt(this.names.Next(), new Position(this.tree.Tree.Find(command.Item)!.Parent, command.Item), this.Rules), dispatcher);

    [EffectMethod]
    public Task Handle(IEvent happened, IDispatcher dispatcher)
    {
        var line = this.outline.Value.Line;
        var after = this.writing.After(line, happened);
        if (after != line)
        {
            dispatcher.Dispatch(new OutlineLineChanged(after));
        }

        return Task.CompletedTask;
    }

    private Task Open(Line line, IDispatcher dispatcher)
    {
        var began = new WritingBegan(line.Item, Opening.Instead);
        this.writing.After(this.outline.Value.Line, began);
        dispatcher.Dispatch(new OutlineLineChanged(new HeldLine(line, Standing.Written)));
        dispatcher.Dispatch(began);
        return Task.CompletedTask;
    }
}

public sealed class OutlineKept(IState<OutlineState> outline) : IKept, IWriter
{
    public const string Key = "outline-line";

    private readonly IState<OutlineState> outline = outline;

    public string Name => Key;

    public string Now => HeldLine.ToKeep(this.outline.Value.Line);

    public bool IsWriting => this.outline.Value.Line is not null;
}

public sealed class OutlineDisplay(TreeStore tree, IState<OutlineState> outline, IEnumerable<IHome> home)
{
    private readonly TreeStore tree = tree;
    private readonly IState<OutlineState> outline = outline;
    private readonly IEnumerable<IHome> home = home;

    public IReadOnlyList<Row> Rows =>
        General.Rows.Of(this.tree, this.home.SingleOrDefault()?.Item, this.outline.Value.Line?.Line.Gap(this.tree.Tree));
}
