using System.Collections.Immutable;
using System.Text.Json;
using Fluxor;
using LineSpike.App.General;
using LineSpike.Domain;

namespace LineSpike.App.D.Lines;

/// Who opened a line. The lines only compare it.
public readonly record struct Opener(string Name);

public sealed record OpenedLine(Opener By, Line Line);

public sealed record OpenLine(OpenedLine Line, Opening Opening);

public sealed record LinesChanged(ImmutableList<OpenedLine> Open) : IEvent;

/// The last one is written in; the ones before it go on when it ends.
public sealed record LinesState(ImmutableList<OpenedLine> Open)
{
    public OpenedLine? Written => this.Open.LastOrDefault();

    public Line? Of(Opener opener) => this.Open.LastOrDefault(line => line.By == opener)?.Line;
}

public sealed class LinesFeature : Feature<LinesState>
{
    public override string GetName() => "lines";

    protected override LinesState GetInitialState() => new([]);
}

public static class LinesReducers
{
    [ReducerMethod]
    public static LinesState On(LinesState state, LinesChanged changed) => new(changed.Open);

    [ReducerMethod]
    public static LinesState On(LinesState state, Rehydrated device) =>
        device.Kept.TryGetValue(LinesKept.Key, out var kept) ? new(JsonSerializer.Deserialize<ImmutableList<OpenedLine>>(kept)!) : state;
}

public sealed class LinesEffects(IState<LinesState> lines, TreeStore tree, INames names)
{
    private readonly IState<LinesState> lines = lines;
    private readonly TreeStore tree = tree;
    private readonly INames names = names;

    [EffectMethod]
    public Task Handle(OpenLine open, IDispatcher dispatcher)
    {
        dispatcher.Dispatch(new LinesChanged((open.Opening is Opening.Over ? this.After(new SaveAndGoOn()) : this.AfterAllEnded()).Add(open.Line)));
        return Task.CompletedTask;
    }

    [EffectMethod]
    public Task Handle(LineKeyPressed pressed, IDispatcher dispatcher)
    {
        if (this.lines.Value.Written?.Line.Item == pressed.Item)
        {
            dispatcher.Dispatch(new LinesChanged(this.After(pressed.Key)));
        }

        return Task.CompletedTask;
    }

    [EffectMethod(typeof(PageHidden))]
    public Task HandleHidden(IDispatcher dispatcher)
    {
        dispatcher.Dispatch(new LinesChanged(this.After(new SaveAndGoOn())));
        return Task.CompletedTask;
    }

    [EffectMethod]
    public Task Handle(SheetWanted wanted, IDispatcher dispatcher)
    {
        if (wanted.By is WantedBy.User)
        {
            dispatcher.Dispatch(new LinesChanged(this.AfterAllEnded()));
        }

        return Task.CompletedTask;
    }

    /// The ones below were saved when something opened over them.
    private ImmutableList<OpenedLine> AfterAllEnded()
    {
        this.After(new SaveAndGoOn());
        return [];
    }

    private ImmutableList<OpenedLine> After(LineKey key)
    {
        if (this.lines.Value.Written is not { } written)
        {
            return [];
        }

        var (line, events) = written.Line.After(key, this.tree.Tree, this.names);
        this.tree.Write(events);
        var below = this.lines.Value.Open.RemoveAt(this.lines.Value.Open.Count - 1);
        return line is null ? below : below.Add(written with { Line = line });
    }
}

public sealed class LinesKept(IState<LinesState> lines) : IKept, IWriter
{
    public const string Key = "lines";

    private readonly IState<LinesState> lines = lines;

    public string Name => Key;

    public string Now => JsonSerializer.Serialize(this.lines.Value.Open);

    public bool IsWriting => !this.lines.Value.Open.IsEmpty;
}

/// The tree with a line in it. A line whose place is not shown stands at the end, so nothing written disappears.
public static class DraftedTree
{
    public static Tree With(this Tree tree, Line? line, ItemId? home) => line switch
    {
        null => tree,
        { New: { } at } when tree.ShowsInside(home, at.Parent) => tree.Drafted(line.Item, at),
        { New: null } when tree.Shows(line.Item) && tree.ShowsInside(home, tree.PositionOf(line.Item).Parent) => tree,
        _ => tree.Drafted(line.Item, tree.EndOf(home)),
    };
}

public static class DraftedRows
{
    public static IReadOnlyList<Row> Of(TreeStore store, ItemId? home, Line? line, Func<ItemId, bool> wanted)
    {
        var unsaved = store.Unsaved.Select(one => one.Item).ToHashSet();
        return [.. Below(store.Tree.With(line, home), home, 0)
            .Where(row => wanted(row.Item.Id))
            .Select(row => new Row(row.Item.Id, row.Depth, row.Item.Title, row.Item.Id == line?.Item ? RowKind.Gap : unsaved.Contains(row.Item.Id) ? RowKind.NotSavedYet : RowKind.Saved))];
    }

    private static IEnumerable<(Item Item, int Depth)> Below(Tree tree, ItemId? parent, int depth) =>
        tree.Inside(parent).SelectMany(item => Below(tree, item.Id, depth + 1).Prepend((item, depth)));
}
