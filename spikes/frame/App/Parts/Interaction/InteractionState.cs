using System.Collections.Immutable;
using Contributions.App.General;
using Contributions.Domain;
using Fluxor;

namespace Contributions.App.Parts.Interaction;

/// CameFrom: the row that was current before, to go back to when the writing is dropped.
public sealed record Draft(PaneId Pane, ItemId Item, string Text, ItemId? CameFrom);

/// One Fluxor state, because where the keyboard is follows from the panes and the writing together.
public sealed record InteractionState(ImmutableDictionary<PaneId, ItemId> Current, Draft? Draft, PaneId KeyboardPane, Keyboard Keyboard)
{
    public ItemId? CurrentIn(PaneId pane) => this.Current.TryGetValue(pane, out var item) ? item : null;

    public InteractionState At(PaneId pane, ItemId item, Keyboard keyboard) =>
        this with { Current = this.Current.SetItem(pane, item), KeyboardPane = pane, Keyboard = keyboard };

    public Presence In(PaneId pane) =>
        new(this.CurrentIn(pane), this.Draft?.Pane == pane ? this.Draft.Item : null, this.KeyboardPane == pane ? this.Keyboard : Keyboard.Elsewhere);
}

public sealed class InteractionFeature : Feature<InteractionState>
{
    public override string GetName() => "interaction";

    protected override InteractionState GetInitialState() => new(ImmutableDictionary<PaneId, ItemId>.Empty, null, PaneId.Left, Keyboard.Elsewhere);
}

public sealed class InteractionPresence(IState<InteractionState> interaction) : IPresence
{
    private readonly IState<InteractionState> interaction = interaction;

    public Presence In(PaneId pane) => this.interaction.Value.In(pane);
}

public sealed class SelectedItem(IState<InteractionState> interaction) : ISelectedItem
{
    private readonly IState<InteractionState> interaction = interaction;

    public ItemId? In(PaneId pane) => this.interaction.Value.CurrentIn(pane);
}
