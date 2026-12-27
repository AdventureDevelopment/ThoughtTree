using Contributions.App.General;
using Contributions.Domain;
using Fluxor;

namespace Contributions.App.Features.Move;

/// The items land one after the other in the order they have in the tree, each with its branch. Nothing moves into itself.
public sealed record MoveItems(IReadOnlySet<ItemId> Items, Position At) : ITreeCommand
{
    public IReadOnlyList<TreeEvent> Decide(Tree tree, ActionId action)
    {
        var moving = tree.Topmost(this.Items).ToHashSet();
        if (this.At.Parent is { } inside && (moving.Contains(inside) || tree.Above(inside).Any(moving.Contains) || !tree.Shows(inside)))
        {
            return [];
        }

        var after = this.At.After;
        while (after is { } anchor && moving.Contains(anchor))
        {
            after = tree.Before(anchor);
        }

        var events = new List<TreeEvent>();
        foreach (var item in moving.Count == 1 ? moving : tree.Outline().Select(row => row.Item.Id).Where(moving.Contains))
        {
            if (tree.Find(item)!.Parent != this.At.Parent || tree.Before(item) != after || events.Count > 0)
            {
                events.Add(new Moved(action, item, new Position(this.At.Parent, after)));
            }

            after = item;
        }

        return events;
    }
}

/// Dragging is one way to move. Which items it is about, it asks the one spot that knows.
public sealed class MoveEffects(IEnumerable<ITargets> targets)
{
    private readonly ITargets? targets = targets.SingleOrDefault();

    [EffectMethod]
    public Task On(ItemDropped dropped, IDispatcher dispatcher)
    {
        var items = this.targets?.Of(dropped.Pane, dropped.Row.Item).Items ?? [dropped.Row.Item];
        dispatcher.Dispatch(new MoveItems(items.ToHashSet(), dropped.At));
        return Task.CompletedTask;
    }
}

public sealed class MoveEntry : IEntry
{
    public string Name => "move";

    public void Register(Registry registry) => registry.Hears(typeof(MoveEffects));
}
