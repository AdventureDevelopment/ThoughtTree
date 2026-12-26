using AppStore.Own.Store;
using AppStore.Shared.Events;
using AppStore.Shared.Tree;

namespace AppStore.Own.Commands;

/// A command calculates events from the states and nothing else.
public interface ITreeCommand
{
    IReadOnlyList<TreeEvent> Decide(States states, Tree tree, IIds ids);

    /// App events that hold only once the tree events are saved.
    IReadOnlyList<IEvent> Afterwards => [];
}

public interface IAppCommand
{
    IReadOnlyList<IEvent> Decide(States states, Tree tree, IIds ids);
}

/// Hands the events of a command to the store they belong to.
public sealed class CommandRunner(Store.Store store, TreeStore tree, IIds ids)
{
    private readonly Store.Store store = store;
    private readonly TreeStore tree = tree;
    private readonly IIds ids = ids;

    public void Run(IAppCommand command) => this.TakeAll(command.Decide(this.store.States, this.tree.Tree, this.ids));

    public async Task Run(ITreeCommand command)
    {
        try
        {
            await this.tree.Write(Origin.ThisDevice, now => command.Decide(this.store.States, now, this.ids));
            this.TakeAll(command.Afterwards);
        }
        catch (Exception reason)
        {
            this.store.Take(new ListenerFailed(reason.Message));
        }
    }

    private void TakeAll(IReadOnlyList<IEvent> events)
    {
        foreach (var next in events)
        {
            this.store.Take(next);
        }
    }
}
