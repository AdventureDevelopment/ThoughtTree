using Contributions.App.General;
using Contributions.App.Parts.Interaction;
using Fluxor;

namespace Contributions.App.Parts.Bar;

public sealed record CommandView(string Name, string Text, bool Available);

/// Asks the offered commands; while selecting they get the ticked items, otherwise the current one. It knows them by name only.
public sealed class CommandBar(IEnumerable<ICommandOffer> offers, IState<InteractionState> interaction, TreeStore tree, IDispatcher dispatcher)
{
    private readonly IReadOnlyList<ICommandOffer> offers = [.. offers];
    private readonly IState<InteractionState> interaction = interaction;
    private readonly TreeStore tree = tree;
    private readonly IDispatcher dispatcher = dispatcher;

    public IReadOnlyList<CommandView> For(PaneId pane)
    {
        var target = this.TargetIn(pane);
        return [.. this.offers.Select(offer => new CommandView(offer.Name, offer.Text, offer.IsAvailable(target, this.tree.Tree)))];
    }

    public void Choose(PaneId pane, string name)
    {
        var target = this.TargetIn(pane);
        if (this.offers.SingleOrDefault(offer => offer.Name == name) is { } chosen && chosen.IsAvailable(target, this.tree.Tree))
        {
            this.dispatcher.Dispatch(chosen.For(target));
        }
    }

    private Target TargetIn(PaneId pane) => this.interaction.Value.Of(pane) switch
    {
        { Ticked: { } ticked } => new Target(pane, [.. ticked]),
        { Current: { } current } => new Target(pane, [current]),
        _ => new Target(pane, []),
    };
}
