using System.Collections.Immutable;
using Fluxor;
using LineSpike.App.B.Lines;
using LineSpike.App.General;
using LineSpike.Domain;

namespace LineSpike.App.B.Capture;

public sealed record OpenCapture;

/// Every item a line of the open sheet had. That the sheet is open is no state: it is, as long as it has a line.
public sealed record CaptureState(ImmutableHashSet<ItemId> Captured);

public sealed class CaptureFeature : Feature<CaptureState>
{
    public override string GetName() => "capture";

    protected override CaptureState GetInitialState() => new([]);
}

public static class CaptureReducers
{
    [ReducerMethod]
    public static CaptureState On(CaptureState state, LinesChanged changed) =>
        new LinesState(changed.Open).Of(CaptureDisplay.Opener) is { } line ? new(state.Captured.Add(line.Item)) : new([]);
}

public sealed class CaptureEffects(TreeStore tree, INames names)
{
    private static readonly ItemId Inbox = CaptureDisplay.Inbox;

    private readonly TreeStore tree = tree;
    private readonly INames names = names;

    [EffectMethod(typeof(OpenCapture))]
    public Task Handle(IDispatcher dispatcher)
    {
        var line = Line.NewAt(this.names.Next(), this.tree.Tree.EndOf(Inbox), new LineRules(EnterMeans.NextLine, EscapeMeans.Keep, Moving.Free, Inbox));
        dispatcher.Dispatch(new OpenLine(new OpenedLine(CaptureDisplay.Opener, line), Opening.Over));
        return Task.CompletedTask;
    }
}

public sealed class CaptureDisplay(IState<CaptureState> capture, IState<LinesState> lines, TreeStore tree)
{
    public static readonly Opener Opener = new("capture");

    public static readonly ItemId Inbox = new("inbox");

    private readonly IState<CaptureState> capture = capture;
    private readonly IState<LinesState> lines = lines;
    private readonly TreeStore tree = tree;

    /// The lines of the sheet; none while it is closed.
    public IReadOnlyList<Row>? Rows => this.lines.Value.Of(Opener) is { } line
        ? General.Rows.Of(this.tree, Inbox, line.Gap(this.tree.Tree), this.capture.Value.Captured.Contains)
        : null;
}
