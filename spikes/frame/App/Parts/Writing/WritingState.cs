using Contributions.App.General;
using Contributions.Domain;
using Fluxor;

namespace Contributions.App.Parts.Writing;

public enum FieldKeyboard
{
    Elsewhere,
    InField,
}

/// Stands in for the active line, which has a spike of its own.
public sealed record Draft(PaneId Pane, ItemId Item, string Text);

public sealed record WritingState(Draft? Draft, FieldKeyboard Keyboard);

public sealed class WritingFeature : Feature<WritingState>
{
    public override string GetName() => "writing";

    protected override WritingState GetInitialState() => new(null, FieldKeyboard.Elsewhere);
}

public sealed class WrittenItem(IState<WritingState> writing) : IWrittenItem
{
    private readonly IState<WritingState> writing = writing;

    public ItemId? In(PaneId pane) => this.writing.Value.Draft is { } draft && draft.Pane == pane ? draft.Item : null;
}
