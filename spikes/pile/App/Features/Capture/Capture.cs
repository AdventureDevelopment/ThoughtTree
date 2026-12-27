using System.Collections.Immutable;
using Contributions.App.Core;
using Contributions.App.Core.Writing;
using Contributions.App.General;
using Contributions.Domain;
using Fluxor;

namespace Contributions.App.Features.Capture;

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
        changed.Of(CaptureDisplay.Opener) is { } line ? new(state.Captured.Add(line.Item)) : state.Captured.IsEmpty ? state : new([]);
}

/// D-203: as "Add here" with the inbox selected; Backspace at the top of the sheet does nothing.
public sealed class CaptureEffects(LineKeeper keeper, IState<LinesState> lines, INames names)
{
    private static readonly LineRules Rules = new(EnterMeans.NextLine, EscapeMeans.Keep, Moving.Free, CaptureDisplay.Inbox, BackspaceAtTheTop.DoesNothing);

    private readonly LineKeeper keeper = keeper;
    private readonly IState<LinesState> lines = lines;
    private readonly INames names = names;

    [EffectMethod(typeof(OpenCapture))]
    public Task OnOpen(IDispatcher dispatcher)
    {
        if (this.lines.Value.Of(CaptureDisplay.Opener) is null)
        {
            var line = Line.NewAt(new ItemId(this.names.Next()), new Position(CaptureDisplay.Inbox, null), Rules);
            this.keeper.Open(new OpenedLine(CaptureDisplay.Opener, line), Opening.Over);
        }

        return Task.CompletedTask;
    }

    [EffectMethod]
    public Task On(BackFor back, IDispatcher dispatcher)
    {
        if (back.Name == CaptureDisplay.Sheet)
        {
            this.keeper.End(CaptureDisplay.Opener);
        }

        return Task.CompletedTask;
    }
}

public sealed record CapturedRow(RowKey Item, int Depth, string? Title);

/// The lines of the sheet; none while it is closed. The one without a title is the line being written.
public sealed class CaptureDisplay(IState<CaptureState> capture, IState<LinesState> lines, TreeStore tree, IEnumerable<ISorting> sorting) : IOpenThings
{
    public static readonly Opener Opener = new("capture");

    public static readonly OpenedName Sheet = new("capture");

    /// The pretend inbox: an item every seed of the spike has.
    public static readonly ItemId Inbox = new("notebook");

    private readonly IReadOnlyList<ISorting> sorting = [.. sorting];
    private readonly IState<CaptureState> capture = capture;
    private readonly IState<LinesState> lines = lines;
    private readonly TreeStore tree = tree;

    public IEnumerable<OpenThing> Open => this.lines.Value.Of(Opener) is null ? [] : [new OpenThing(Sheet, null)];

    /// D-88: no Capture button while sorting.
    public bool HasButton => !this.sorting.IsOn();

    public IReadOnlyList<CapturedRow>? Rows()
    {
        if (this.lines.Value.Of(Opener) is not { } line)
        {
            return null;
        }

        var now = this.tree.Tree;
        var captured = this.capture.Value.Captured;
        List<ViewRow> rows = [.. now.OutlineOf(Inbox).Where(row => captured.Contains(row.Item.Id)).Select(row => new ViewRow(row.Item.Id, row.Depth))];
        if (!rows.Exists(row => row.Item == line.Item))
        {
            var (index, depth) = Gap.PlaceOf(rows, line.PlaceIn(now), Inbox) ?? (rows.Count, 0);
            rows.Insert(index, new ViewRow(line.Item, depth));
        }

        return [.. rows.Select(row => new CapturedRow(RowKey.Of(row.Item), row.Depth, row.Item == line.Item ? null : now.Find(row.Item)!.Title))];
    }
}
