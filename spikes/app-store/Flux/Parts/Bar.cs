using AppStore.Flux.General;
using AppStore.Flux.Parts.Interaction;
using AppStore.Shared.Display;
using AppStore.Shared.States;
using AppStore.Shared.Tree;
using Fluxor;

namespace AppStore.Flux.Parts.Bar;

/// Asks the offered commands and hands them the ticked items; it knows them by name only.
public sealed class CommandBar(IEnumerable<ICommandOffer> offers, IState<InteractionState> interaction, TreeStore tree, IDispatcher dispatcher)
{
    private readonly IReadOnlyList<ICommandOffer> offers = [.. offers];
    private readonly IState<InteractionState> interaction = interaction;
    private readonly TreeStore tree = tree;
    private readonly IDispatcher dispatcher = dispatcher;

    public IReadOnlyList<CommandView> For(PaneId? pane) =>
        [.. this.offers.Where(offer => offer.WorksOn == Kind(pane)).Select(offer => new CommandView(offer.Name, offer.Text, offer.IsAvailable(this.Items(pane), this.tree.Tree)))];

    public void Choose(PaneId? pane, string name)
    {
        if (this.offers.SingleOrDefault(offer => offer.Name == name) is { } chosen && chosen.IsAvailable(this.Items(pane), this.tree.Tree))
        {
            this.dispatcher.Dispatch(chosen.For(this.Items(pane)));
        }
    }

    private static WorksOn Kind(PaneId? pane) => pane is null ? WorksOn.TheApp : WorksOn.Items;

    private IReadOnlyCollection<ItemId> Items(PaneId? pane) => pane is { } one ? this.interaction.Value.Panes.Of(one).Ticked : [];
}
