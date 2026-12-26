using AppStore.Own.Commands;
using AppStore.Own.Slices;
using AppStore.Own.Store;
using AppStore.Shared.States;
using AppStore.Shared.Tree;

namespace AppStore.Own.Features.Archive;

public sealed record ArchiveTicked(PaneId Pane) : ITreeCommand
{
    public IReadOnlyList<TreeEvent> Decide(States states, Tree tree, IIds ids)
    {
        var action = ids.NextAction();
        return [.. states.Of(Keys.Pane(this.Pane)).Ticked.Select(item => new Archived(action, item))];
    }
}
