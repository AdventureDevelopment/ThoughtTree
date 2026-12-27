using Contributions.App.General;
using Contributions.Domain;
using Fluxor;

namespace Contributions.App.Parts.Decorations;

/// The plain way: after every event it works out the looks of every signed-up row again and tells the rows that now look different.
public sealed class DecorationsPart : ILooks, IDisposable
{
    private readonly IReadOnlyList<IDecorator> decorators;
    private readonly IState<TreeState> tree;
    private readonly IDispatcher dispatcher;
    private readonly IActionSubscriber events;
    private readonly HashSet<SignedUp> rows = [];

    public DecorationsPart(IEnumerable<IDecorator> decorators, IState<TreeState> tree, IDispatcher dispatcher, IActionSubscriber events)
    {
        (this.decorators, this.tree, this.dispatcher, this.events) = ([.. decorators], tree, dispatcher, events);
        this.events.SubscribeToAction<IEvent>(this, _ => this.WorkOutAgain());
    }

    public ISignedUp SignUp(PaneId pane, RowKey row, Action<IReadOnlyList<Decoration>> told)
    {
        var signedUp = new SignedUp(this, pane, row, told);
        this.rows.Add(signedUp);
        signedUp.Tell(this.LooksOf(signedUp));
        return signedUp;
    }

    public void Dispose() => this.events.UnsubscribeFromAllActions(this);

    private void WorkOutAgain()
    {
        foreach (var row in this.rows.ToArray())
        {
            var looks = this.LooksOf(row);
            if (!looks.SequenceEqual(row.Looks))
            {
                row.Tell(looks);
            }
        }
    }

    private IReadOnlyList<Decoration> LooksOf(SignedUp row) =>
        this.tree.Value.Tree.Find(row.Row.Item) is { } item ? [.. this.decorators.SelectMany(decorator => decorator.For(row.Pane, item))] : [];

    private sealed class SignedUp(DecorationsPart owner, PaneId pane, RowKey row, Action<IReadOnlyList<Decoration>> told) : ISignedUp
    {
        private readonly DecorationsPart owner = owner;
        private readonly Action<IReadOnlyList<Decoration>> told = told;

        public PaneId Pane { get; } = pane;

        public RowKey Row { get; } = row;

        public IReadOnlyList<Decoration> Looks { get; private set; } = [];

        public void Tell(IReadOnlyList<Decoration> looks)
        {
            this.Looks = looks;
            this.told(looks);
        }

        public void Tap(Mark mark) => this.owner.dispatcher.Dispatch(new DecorationTapped(this.Pane, this.Row, mark.By, mark.Text));

        public void Dispose() => this.owner.rows.Remove(this);
    }
}

public sealed class DecorationsEntry : IEntry
{
    public string Name => "decorations";

    public void Register(Registry registry) => registry.Brings<ILooks, DecorationsPart>();
}
