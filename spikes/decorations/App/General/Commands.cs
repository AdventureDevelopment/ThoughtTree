using Contributions.Domain;
using Fluxor;

namespace Contributions.App.General;

/// What a menu hands a command: the items it is about, and the pane, because views belong to a pane.
public sealed record Target(PaneId Pane, IReadOnlyList<ItemId> Items);

/// The first contribution: what can be done with these items.
public interface ICommandOffer
{
    string Name { get; }

    string Text { get; }

    bool IsAvailable(Target target, Tree tree);

    object For(Target target);
}

/// A command that changes the tree decides on the tree it is given when its turn comes.
public interface ITreeCommand
{
    IReadOnlyList<TreeEvent> Decide(Tree tree, ActionId action);
}

public sealed class TreeCommandEffects(TreeStore tree, INames names)
{
    private readonly TreeStore tree = tree;
    private readonly INames names = names;

    [EffectMethod]
    public Task Handle(ITreeCommand command, IDispatcher dispatcher) =>
        this.tree.Write(now => command.Decide(now, new ActionId(this.names.Next())));
}
