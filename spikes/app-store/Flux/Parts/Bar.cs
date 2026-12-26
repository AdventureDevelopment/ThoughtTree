using AppStore.Flux.General;
using AppStore.Flux.Parts.Interaction;
using AppStore.Shared.Display;
using AppStore.Shared.States;
using AppStore.Shared.Tree;
using Fluxor;

namespace AppStore.Flux.Parts.Bar;

/// Asks the offered commands and hands them the ticked items; it knows them by name only.
public sealed class CommandBar(IEnumerable<ICommandOffer> offers, IState<PanesState> panes, IState<TreeState> tree, IDispatcher dispatcher)
{
    private readonly IReadOnlyList<ICommandOffer> offers = [.. offers];
    private readonly IState<PanesState> panes = panes;
    private readonly IState<TreeState> tree = tree;
    private readonly IDispatcher dispatcher = dispatcher;

    public IEnumerable<IStateChangedNotifier> DependsOn => this.offers.Select(offer => offer.DependsOn).OfType<IStateChangedNotifier>();

    public IReadOnlyList<CommandView> ForItems(PaneId pane) => this.Of(WorksOn.Items, this.Ticked(pane));

    public IReadOnlyList<CommandView> ForTheApp() => this.Of(WorksOn.TheApp, []);

    public void ChooseForItems(PaneId pane, string name) => this.Choose(name, this.Ticked(pane));

    public void ChooseForTheApp(string name) => this.Choose(name, []);

    private IReadOnlyCollection<ItemId> Ticked(PaneId pane) => this.panes.Value.Of(pane).Ticked;

    private List<CommandView> Of(WorksOn kind, IReadOnlyCollection<ItemId> items) =>
        [.. this.offers.Where(offer => offer.WorksOn == kind).Select(offer => new CommandView(offer.Name, offer.Text, offer.IsAvailable(items, this.tree.Value.Tree)))];

    private void Choose(string name, IReadOnlyCollection<ItemId> items)
    {
        var offer = this.offers.Single(one => one.Name == name);
        if (offer.IsAvailable(items, this.tree.Value.Tree))
        {
            this.dispatcher.Dispatch(offer.For(items));
        }
    }
}
