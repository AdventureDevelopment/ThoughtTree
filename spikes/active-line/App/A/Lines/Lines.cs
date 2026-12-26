using System.Collections.Immutable;
using System.Text.Json;
using Fluxor;
using LineSpike.App.General;
using LineSpike.Domain;

namespace LineSpike.App.A.Lines;

public readonly record struct OwnerName(string Name);

/// What writing means for whoever a line belongs to. Found by its name, because a line has to survive a reload and an object with methods does not.
public interface ILineOwner
{
    OwnerName Name { get; }

    LineRules Rules { get; }

    IEvent? Began(ItemId item);

    IEvent? Ended();
}

public sealed record OpenedLine(OwnerName Owner, Line Line);

public sealed record OpenLine(OpenedLine Line, Opening Opening);

public sealed record LinesChanged(ImmutableList<OpenedLine> Open) : IEvent;

/// The last one is written in; the ones before it go on when it ends.
public sealed record LinesState(ImmutableList<OpenedLine> Open)
{
    public OpenedLine? Written => this.Open.LastOrDefault();

    public Line? Of(OwnerName owner) => this.Open.LastOrDefault(line => line.Owner == owner)?.Line;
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

public sealed class LinesEffects(IState<LinesState> lines, TreeStore tree, INames names, IEnumerable<ILineOwner> owners)
{
    private readonly IState<LinesState> lines = lines;
    private readonly TreeStore tree = tree;
    private readonly INames names = names;
    private readonly IReadOnlyDictionary<OwnerName, ILineOwner> owners = owners.ToDictionary(owner => owner.Name);

    [EffectMethod]
    public Task Handle(OpenLine open, IDispatcher dispatcher)
    {
        this.Change((open.Opening is Opening.Over ? this.After(new SaveAndGoOn()) : this.AfterAllEnded()).Add(open.Line), dispatcher);
        return Task.CompletedTask;
    }

    [EffectMethod]
    public Task Handle(LineKeyPressed pressed, IDispatcher dispatcher)
    {
        if (this.lines.Value.Written?.Line.Item == pressed.Item)
        {
            this.Change(this.After(pressed.Key), dispatcher);
        }

        return Task.CompletedTask;
    }

    [EffectMethod(typeof(PageHidden))]
    public Task HandleHidden(IDispatcher dispatcher)
    {
        this.Change(this.After(new SaveAndGoOn()), dispatcher);
        return Task.CompletedTask;
    }

    [EffectMethod]
    public Task Handle(SheetWanted wanted, IDispatcher dispatcher)
    {
        if (wanted.By is WantedBy.User)
        {
            this.Change(this.AfterAllEnded(), dispatcher);
        }

        return Task.CompletedTask;
    }

    private void Change(ImmutableList<OpenedLine> after, IDispatcher dispatcher)
    {
        var before = this.lines.Value.Open;
        dispatcher.Dispatch(new LinesChanged(after));
        var began = after.Where(line => !before.Exists(one => one.Line.Item == line.Line.Item)).Select(line => this.owners[line.Owner].Began(line.Line.Item));
        var ended = before.Where(line => !after.Exists(one => one.Owner == line.Owner)).Select(line => this.owners[line.Owner].Ended());
        foreach (var told in began.Concat(ended).OfType<IEvent>().ToList())
        {
            dispatcher.Dispatch(told);
        }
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

        var (line, events) = (written.Line with { Rules = this.owners[written.Owner].Rules }).After(key, this.tree.Tree, this.names);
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
