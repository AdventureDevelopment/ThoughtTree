using System.Collections.Immutable;
using Fluxor;
using LineSpike.App.General;
using LineSpike.Domain;

namespace LineSpike.App.A.Capture;

public sealed record OpenCapture;

public sealed record CaptureLineBegan(ItemId Item) : IEvent;

public sealed record CaptureLineEnded : IEvent;

/// What Capture needs: a line to write in, and where it stands.
public interface ICaptureGap
{
    Gap? Gap { get; }

    void New(Position at);
}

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
    public static CaptureState On(CaptureState state, CaptureLineBegan began) => new(state.Captured.Add(began.Item));

    [ReducerMethod(typeof(CaptureLineEnded))]
    public static CaptureState OnEnded(CaptureState state) => new([]);
}

public sealed class CaptureEffects(TreeStore tree, ICaptureGap gap)
{
    private readonly TreeStore tree = tree;
    private readonly ICaptureGap gap = gap;

    [EffectMethod(typeof(OpenCapture))]
    public Task Handle(IDispatcher dispatcher)
    {
        this.gap.New(this.tree.Tree.EndOf(CaptureDisplay.Inbox));
        return Task.CompletedTask;
    }
}

public sealed class CaptureDisplay(IState<CaptureState> capture, ICaptureGap gap, TreeStore tree)
{
    public static readonly ItemId Inbox = new("inbox");

    private readonly IState<CaptureState> capture = capture;
    private readonly ICaptureGap gap = gap;
    private readonly TreeStore tree = tree;

    /// The lines of the sheet; none while it is closed.
    public IReadOnlyList<Row>? Rows => this.gap.Gap is { } gap
        ? General.Rows.Of(this.tree, Inbox, gap, this.capture.Value.Captured.Contains)
        : null;
}
