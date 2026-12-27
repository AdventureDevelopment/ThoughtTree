using Contributions.App.General;
using Fluxor;

namespace Contributions.App.Parts.Bar;

public sealed record CommandView(string Name, string Text, bool Available);

/// Asks the offered commands. While somebody fills its place, the usual contents wait and only the commands for several items stay. It knows all of them by name only.
public sealed class CommandBar(IEnumerable<ICommandOffer> offers, IEnumerable<IFillsBar> fillers, IEnumerable<ITargets> targets, TreeStore tree, IDispatcher dispatcher)
{
    private readonly IReadOnlyList<ICommandOffer> offers = [.. offers];
    private readonly IReadOnlyList<IFillsBar> fillers = [.. fillers];
    private readonly ITargets? targets = targets.SingleOrDefault();
    private readonly TreeStore tree = tree;
    private readonly IDispatcher dispatcher = dispatcher;

    public bool IsFilled(PaneId pane) => this.fillers.Any(filler => filler.In(pane));

    public IReadOnlyList<CommandView> For(PaneId pane)
    {
        var target = this.TargetIn(pane);
        return [.. this.Offered(pane).Select(offer => new CommandView(offer.Name, offer.Text, offer.IsAvailable(target, this.tree.Tree)))];
    }

    public void Choose(PaneId pane, string name)
    {
        var target = this.TargetIn(pane);
        if (this.Offered(pane).SingleOrDefault(offer => offer.Name == name) is { } chosen && chosen.IsAvailable(target, this.tree.Tree))
        {
            this.dispatcher.Dispatch(chosen.For(target));
        }
    }

    private IEnumerable<ICommandOffer> Offered(PaneId pane) => this.IsFilled(pane) ? this.offers.Where(offer => offer.Reach is Reach.SeveralItems) : this.offers;

    private Target TargetIn(PaneId pane) => this.targets?.Of(pane) ?? new Target(pane, []);
}
