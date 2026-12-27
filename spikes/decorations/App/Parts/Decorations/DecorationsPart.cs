using Contributions.App.General;
using Contributions.Domain;
using Fluxor;

namespace Contributions.App.Parts.Decorations;

/// After every event it takes each contributor's looks and compares them with the ones before. Where they differ it works out the rows of that pane again;
/// where only the tree changed, the rows of the items its events name. It tells the rows that now look different.
public sealed class DecorationsPart : IDecorations, IDisposable
{
    private readonly IReadOnlyList<IDecorator> decorators;
    private readonly IState<TreeState> tree;
    private readonly IDispatcher dispatcher;
    private readonly IActionSubscriber events;
    private readonly Dictionary<PaneId, Pane> panes;

    public DecorationsPart(IEnumerable<IDecorator> decorators, IState<TreeState> tree, IDispatcher dispatcher, IActionSubscriber events)
    {
        (this.decorators, this.tree, this.dispatcher, this.events) = ([.. decorators], tree, dispatcher, events);
        this.panes = Enum.GetValues<PaneId>().ToDictionary(pane => pane, pane => new Pane(this.LooksIn(pane)));
        this.events.SubscribeToAction<IEvent>(this, this.Hear);
    }

    public ISignedUp SignUp(PaneId pane, RowKey row, Action<IReadOnlyList<Decoration>> told)
    {
        var signedUp = new SignedUp(this, pane, row, told);
        this.panes[pane].Rows[row] = signedUp;
        signedUp.Tell(this.Of(row, this.LooksIn(pane)));
        return signedUp;
    }

    public void Dispose() => this.events.UnsubscribeFromAllActions(this);

    private IReadOnlyList<Looks?> LooksIn(PaneId pane) => [.. this.decorators.Select(decorator => decorator.In(pane))];

    private void Hear(IEvent happened)
    {
        foreach (var (id, pane) in this.panes)
        {
            var (before, now) = (pane.Looks, this.LooksIn(id));
            pane.Looks = now;
            var changed = before.Zip(now).Where(looks => looks.First != looks.Second).ToList();
            var concerned = changed.Count > 0 ? pane.Rows.Values.Where(row => this.LooksDifferent(row, changed)) : [];
            foreach (var row in concerned.Concat(Touched(pane, happened)).ToList())
            {
                row.TellIfDifferent(this.Of(row.Row, now));
            }
        }
    }

    private static IEnumerable<SignedUp> Touched(Pane pane, IEvent happened) => happened switch
    {
        TreeEventsArrived { Events: [] } => pane.Rows.Values,
        TreeEventsArrived arrived => arrived.Events.Select(one => pane.Rows.GetValueOrDefault(RowKey.Of(one.Item))).OfType<SignedUp>(),
        _ => [],
    };

    private bool LooksDifferent(SignedUp row, IReadOnlyList<(Looks? Before, Looks? Now)> changed) =>
        this.tree.Value.Tree.Find(row.Row.Item) is { } item && changed.Any(looks => !(looks.Before?.Of(item) ?? []).SequenceEqual(looks.Now?.Of(item) ?? []));

    private IReadOnlyList<Decoration> Of(RowKey row, IReadOnlyList<Looks?> looks) =>
        this.tree.Value.Tree.Find(row.Item) is { } item ? [.. looks.OfType<Looks>().SelectMany(one => one.Of(item))] : [];

    private sealed class Pane(IReadOnlyList<Looks?> looks)
    {
        public IReadOnlyList<Looks?> Looks { get; set; } = looks;

        public Dictionary<RowKey, SignedUp> Rows { get; } = [];
    }

    private sealed class SignedUp(DecorationsPart owner, PaneId pane, RowKey row, Action<IReadOnlyList<Decoration>> told) : ISignedUp
    {
        private readonly DecorationsPart owner = owner;
        private readonly PaneId pane = pane;
        private readonly Action<IReadOnlyList<Decoration>> told = told;
        private IReadOnlyList<Decoration> looks = [];

        public RowKey Row { get; } = row;

        public void Tell(IReadOnlyList<Decoration> looks)
        {
            this.looks = looks;
            this.told(looks);
        }

        public void TellIfDifferent(IReadOnlyList<Decoration> looks)
        {
            if (!looks.SequenceEqual(this.looks))
            {
                this.Tell(looks);
            }
        }

        public void Tap(Mark mark) => this.owner.dispatcher.Dispatch(new DecorationTapped(this.pane, this.Row, mark.By, mark.Text));

        public void Dispose()
        {
            if (this.owner.panes[this.pane].Rows.GetValueOrDefault(this.Row) == this)
            {
                this.owner.panes[this.pane].Rows.Remove(this.Row);
            }
        }
    }
}

public sealed class DecorationsEntry : IEntry
{
    public string Name => "decorations";

    public void Register(Registry registry) => registry.Brings<IDecorations, DecorationsPart>();
}
