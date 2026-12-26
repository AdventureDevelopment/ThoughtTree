using AppStore.Own.Commands;
using AppStore.Own.Slices;
using AppStore.Own.Store;
using AppStore.Shared.Tree;

namespace AppStore.Own.Features.Undo;

public sealed record UndoArchive : ITreeCommand
{
    public IReadOnlyList<TreeEvent> Decide(States states, Tree tree, IIds ids)
    {
        var action = ids.NextAction();
        return
        [
            .. states.Of(Keys.Message).Archived
                .Where(item => tree.Find(item) is { Archived: true })
                .Select(item => new Unarchived(action, item)),
        ];
    }
}
