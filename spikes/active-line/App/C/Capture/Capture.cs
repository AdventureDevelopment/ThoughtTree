using System.Collections.Immutable;
using Fluxor;
using LineSpike.App.C.Writing;
using LineSpike.App.General;
using LineSpike.Domain;

namespace LineSpike.App.C.Capture;

public sealed record OpenCapture;

public sealed record CaptureLineChanged(HeldLine? Line) : IEvent;

/// The line, and every item a line of the open sheet had. That the sheet is open is no state: it is, as long as it has a line.
public sealed record CaptureState(HeldLine? Line, ImmutableHashSet<ItemId> Captured);

public sealed class CaptureFeature : Feature<CaptureState>
{
    public override string GetName() => "capture";

    protected override CaptureState GetInitialState() => new(null, []);
}

public static class CaptureReducers
{
    [ReducerMethod]
    public static CaptureState On(CaptureState state, CaptureLineChanged changed) =>
        new(changed.Line, changed.Line is { } line ? state.Captured.Add(line.Line.Item) : []);

    [ReducerMethod]
    public static CaptureState On(CaptureState state, Rehydrated device) => state with { Line = HeldLine.From(device, CaptureKept.Key) };
}

public sealed class CaptureEffects(IState<CaptureState> capture, LineWriting writing, TreeStore tree, INames names)
{
    private readonly IState<CaptureState> capture = capture;
    private readonly LineWriting writing = writing;
    private readonly TreeStore tree = tree;
    private readonly INames names = names;

    [EffectMethod(typeof(OpenCapture))]
    public Task HandleOpen(IDispatcher dispatcher)
    {
        var rules = new LineRules(EnterMeans.NextLine, EscapeMeans.Keep, Moving.Free, CaptureDisplay.Inbox);
        var line = Line.NewAt(this.names.Next(), this.tree.Tree.EndOf(CaptureDisplay.Inbox), rules);
        dispatcher.Dispatch(new CaptureLineChanged(new HeldLine(line, Standing.Written)));
        dispatcher.Dispatch(new WritingBegan(line.Item, Opening.Over));
        return Task.CompletedTask;
    }

    [EffectMethod]
    public Task Handle(IEvent happened, IDispatcher dispatcher)
    {
        var line = this.capture.Value.Line;
        var after = this.writing.After(line, happened);
        if (after != line)
        {
            dispatcher.Dispatch(new CaptureLineChanged(after));
            if (after is null)
            {
                dispatcher.Dispatch(new WritingOverEnded());
            }
        }

        return Task.CompletedTask;
    }
}

public sealed class CaptureKept(IState<CaptureState> capture) : IKept, IWriter
{
    public const string Key = "capture-line";

    private readonly IState<CaptureState> capture = capture;

    public string Name => Key;

    public string Now => HeldLine.ToKeep(this.capture.Value.Line);

    public bool IsWriting => this.capture.Value.Line is not null;
}

public sealed class CaptureDisplay(IState<CaptureState> capture, TreeStore tree)
{
    public static readonly ItemId Inbox = new("inbox");

    private readonly IState<CaptureState> capture = capture;
    private readonly TreeStore tree = tree;

    /// The lines of the sheet; none while it is closed.
    public IReadOnlyList<Row>? Rows => this.capture.Value.Line is { } line
        ? General.Rows.Of(this.tree, Inbox, line.Line.Gap(this.tree.Tree), this.capture.Value.Captured.Contains)
        : null;
}
