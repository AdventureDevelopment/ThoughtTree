using System.Collections.Immutable;
using System.Text.Json.Serialization;
using AppStore.Flux.General;
using AppStore.Shared.Parts.Interaction;
using AppStore.Shared.Persist;
using AppStore.Shared.States;
using AppStore.Shared.Tree;
using Fluxor;

namespace AppStore.Flux.Parts.Interaction;

public enum KeyboardSpot
{
    Tick,
    TitleField,
}

public sealed record Panes(ImmutableDictionary<PaneId, PaneState> ByPane, PaneId Keyboard, KeyboardSpot Spot)
{
    public static readonly Panes Start = new(ImmutableDictionary<PaneId, PaneState>.Empty, PaneId.Left, KeyboardSpot.Tick);

    public PaneState Of(PaneId pane) => this.ByPane.GetValueOrDefault(pane, PaneState.Start);

    public Panes With(PaneId pane, PaneState state) => this with { ByPane = this.ByPane.SetItem(pane, state) };

    public Panes Fitting(Tree tree)
    {
        var fitting = this.ByPane.ToImmutableDictionary(pane => pane.Key, pane => pane.Value.Fitting(tree));
        return fitting.All(pane => ReferenceEquals(pane.Value, this.ByPane[pane.Key])) ? this : this with { ByPane = fitting };
    }
}

/// Out of sight: its item was archived elsewhere. The text is kept.
public enum Sight
{
    InSight,
    OutOfSight,
}

public sealed record Draft(WriterId Writer, PaneId Pane, ItemId Item, string Text, Sight Sight)
{
    public Draft Fitting(Tree tree) =>
        this with { Sight = tree.Find(this.Item) is null || tree.Shows(this.Item) ? Sight.InSight : Sight.OutOfSight };
}

public sealed record TickView(bool Ticked, bool Focused, bool HasKeyboard);

public sealed record TitleView(string Text, bool HasKeyboard);

/// One Fluxor state for three slices, because where the keyboard is follows from all three.
public sealed record InteractionState(Panes Panes, Draft? Draft, ImmutableList<SheetId> Sheets)
{
    public SheetId? OpenSheet => this.Sheets.IsEmpty || this.Draft is { Sight: Sight.InSight } ? null : this.Sheets[0];

    public TickView TickOf(RowPlace row)
    {
        var pane = this.Panes.Of(row.Pane);
        var focused = pane.Focused == row.Item;
        return new TickView(pane.Ticked.Contains(row.Item), focused, focused && this.KeyboardIsAt(row.Pane, KeyboardSpot.Tick));
    }

    public TitleView? TitleOf(TitlePlace place) =>
        this.Draft is { Sight: Sight.InSight } draft && draft.Writer == place.Writer && draft.Pane == place.Pane && (place.Item is null || place.Item == draft.Item)
            ? new TitleView(draft.Text, this.KeyboardIsAt(place.Pane, KeyboardSpot.TitleField))
            : null;

    private bool KeyboardIsAt(PaneId pane, KeyboardSpot spot) => this.OpenSheet is null && this.Panes.Keyboard == pane && this.Panes.Spot == spot;
}

public sealed record SavedPanes(Dictionary<PaneId, PaneState> ByPane, PaneId Keyboard, KeyboardSpot Spot);

public sealed record SavedDraft(Draft? Draft);

[JsonSerializable(typeof(SavedPanes))]
[JsonSerializable(typeof(SavedDraft))]
public sealed partial class InteractionJson : JsonSerializerContext;

public sealed class InteractionFeature : Feature<InteractionState>, ISavedSlice
{
    public static readonly SavedAs SavedPanes = new("panes", 1, InteractionJson.Default.SavedPanes);
    public static readonly SavedAs SavedDraft = new("writing", 1, InteractionJson.Default.SavedDraft);

    public IReadOnlyList<SavedPiece> Pieces =>
    [
        new(SavedPanes, this.State.Panes, () => new SavedPanes(new(this.State.Panes.ByPane), this.State.Panes.Keyboard, this.State.Panes.Spot)),
        new(SavedDraft, this.State.Draft, () => new SavedDraft(this.State.Draft)),
    ];

    public override string GetName() => "interaction";

    protected override InteractionState GetInitialState() => new(Panes.Start, null, []);
}
