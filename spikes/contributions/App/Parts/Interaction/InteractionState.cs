using System.Collections.Immutable;
using Contributions.App.General;
using Contributions.Domain;
using Fluxor;

namespace Contributions.App.Parts.Interaction;

/// Ticked is null while nobody selects.
public sealed record PaneState(ItemId? Current, ImmutableHashSet<ItemId>? Ticked)
{
    public static readonly PaneState Start = new(null, null);

    public PaneState Toggle(ItemId item) =>
        this.Ticked is { } ticked ? this with { Ticked = ticked.Contains(item) ? ticked.Remove(item) : ticked.Add(item) } : this;

    public PaneState Fitting(Tree tree, ItemId? written)
    {
        var gone = this.Ticked?.Where(item => !tree.Shows(item)).ToList() ?? [];
        var current = this.Current is { } item && (item == written || tree.Shows(item)) ? this.Current : null;
        return current == this.Current && gone.Count == 0 ? this : new PaneState(current, this.Ticked?.Except(gone));
    }
}

/// CameFrom: the row that was current before, to go back to when the writing is dropped.
public sealed record Draft(PaneId Pane, ItemId Item, string Text, ItemId? CameFrom);

/// One Fluxor state, because where the keyboard is follows from the panes and the writing together.
public sealed record InteractionState(ImmutableDictionary<PaneId, PaneState> Panes, Draft? Draft, PaneId KeyboardPane, Keyboard Keyboard)
{
    public PaneState Of(PaneId pane) => this.Panes.GetValueOrDefault(pane, PaneState.Start);

    public InteractionState With(PaneId pane, PaneState state) => this with { Panes = this.Panes.SetItem(pane, state) };

    public InteractionState At(PaneId pane, ItemId? item, Keyboard keyboard) =>
        this.With(pane, this.Of(pane) with { Current = item }) with { KeyboardPane = pane, Keyboard = keyboard };

    public Presence In(PaneId pane) =>
        new(this.Of(pane).Current, this.Draft?.Pane == pane ? this.Draft.Item : null, this.KeyboardPane == pane ? this.Keyboard : Keyboard.Elsewhere);
}

public sealed class InteractionFeature : Feature<InteractionState>
{
    public override string GetName() => "interaction";

    protected override InteractionState GetInitialState() => new(ImmutableDictionary<PaneId, PaneState>.Empty, null, PaneId.Left, Keyboard.Elsewhere);
}

public sealed class InteractionPresence(IState<InteractionState> interaction) : IPresence
{
    private readonly IState<InteractionState> interaction = interaction;

    public Presence In(PaneId pane) => this.interaction.Value.In(pane);
}
