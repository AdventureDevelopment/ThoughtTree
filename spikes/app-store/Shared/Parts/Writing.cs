using AppStore.Shared.States;
using AppStore.Shared.Tree;

namespace AppStore.Shared.Parts.Writing;

public static class WritingDisplay
{
    public static bool IsWriting(WritingState writing, Tree.Tree tree) =>
        writing.Draft is { } draft && tree.Shows(draft.Item);
}

public sealed record Draft(PaneId Pane, ItemId Item, string Text);

public sealed record WritingState(Draft? Draft)
{
    public static readonly WritingState Start = new((Draft?)null);
}
