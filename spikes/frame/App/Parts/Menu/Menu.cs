using Contributions.App.General;
using Contributions.Domain;
using Fluxor;

namespace Contributions.App.Parts.Menu;

public sealed record MenuState(PaneId Pane, ItemId? Item);

public sealed class MenuFeature : Feature<MenuState>
{
    public override string GetName() => "menu";

    protected override MenuState GetInitialState() => new(PaneId.Left, null);
}

public static class MenuReducers
{
    [ReducerMethod]
    public static MenuState On(MenuState state, MenuAsked asked) => new(asked.Pane, asked.Row.Item);
}

public sealed record MenuLine(string Name, string Text);

/// The commands for the item the menu was opened on, or for all picked items if it is one of them.
public sealed class ItemMenu(IEnumerable<ICommandOffer> offers, IState<MenuState> menu, IEnumerable<ITargets> targets, TreeStore tree, IDispatcher dispatcher)
{
    private readonly IReadOnlyList<ICommandOffer> offers = [.. offers];
    private readonly IState<MenuState> menu = menu;
    private readonly ITargets? targets = targets.SingleOrDefault();
    private readonly TreeStore tree = tree;
    private readonly IDispatcher dispatcher = dispatcher;

    public int Count => this.Target.Items.Count;

    public IReadOnlyList<MenuLine> Lines => [.. this.Offered.Select(offer => new MenuLine(offer.Name, offer.Text))];

    private Target Target => this.menu.Value is { Item: { } item } asked && this.targets is { } targets ? targets.Of(asked.Pane, item) : new Target(this.menu.Value.Pane, []);

    private IEnumerable<ICommandOffer> Offered
    {
        get
        {
            var target = this.Target;
            return this.offers.Where(offer => (target.Items.Count <= 1 || offer.Reach is Reach.SeveralItems) && offer.IsAvailable(target, this.tree.Tree));
        }
    }

    /// The menu closes first, so that what the command opens stands on the page as it was before the menu.
    public void Choose(string name)
    {
        if (this.Offered.SingleOrDefault(offer => offer.Name == name) is { } chosen)
        {
            var command = chosen.For(this.Target);
            this.dispatcher.Dispatch(new OverlayClosed(new OpenedName(MenuAsked.Menu)));
            this.dispatcher.Dispatch(command);
        }
    }
}
