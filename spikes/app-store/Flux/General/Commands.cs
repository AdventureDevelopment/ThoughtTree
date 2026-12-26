using AppStore.Shared.Events;
using AppStore.Shared.Tree;
using Fluxor;

namespace AppStore.Flux.General;

/// A command that changes the tree: it carries what it works on and decides on the tree it is given.
public interface ITreeCommand
{
    IReadOnlyList<TreeEvent> Decide(Tree tree, IIds ids);
}

public enum WorksOn
{
    TheApp,
    Items,
}

/// The form in which a feature offers a command to bars, menus and shortcuts.
public interface ICommandOffer
{
    string Name { get; }

    string Text { get; }

    WorksOn WorksOn { get; }

    /// Whatever state of its own feature the answer depends on; the bar asks again when it changes.
    IStateChangedNotifier? DependsOn { get; }

    bool IsAvailable(IReadOnlyCollection<ItemId> items, Tree tree);

    object For(IReadOnlyCollection<ItemId> items);
}

/// What a slice says when it wants to be saved; persist asks for this and knows no state.
public interface ISavedSlice
{
    Shared.Persist.SavedAs SavedAs { get; }

    object ToSave { get; }
}

public sealed class TreeCommandEffects(TreeStore tree, IIds ids)
{
    private readonly TreeStore tree = tree;
    private readonly IIds ids = ids;

    [EffectMethod]
    public Task Handle(ITreeCommand command, IDispatcher dispatcher) =>
        this.tree.Write(Origin.ThisDevice, now => command.Decide(now, this.ids));
}
