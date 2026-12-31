using System.Collections.Immutable;
using ThoughtTree.Client.App.Framework.Contracts;
using ThoughtTree.Domain.Clock;
using ThoughtTree.Domain.Outline;
using ThoughtTree.Testing.Framework.Parts;

namespace ThoughtTree.Client.App.Specs.Support;

internal sealed class TwoFeatures
{
    private static readonly DeviceId Laptop = new("laptop");
    private static readonly ActionId Action = new("action");

    private readonly List<Exception> errors = [];
    private readonly FeaturesInSpecs features;
    private Projector log = Projector.Empty;
    private string tree = "first";

    public TwoFeatures() => this.features = FeaturesInSpecs.ReportingErrorsTo(this.errors, Keep);

    private TwoFeatures(FeaturesInSpecs features) => this.features = features;

    public IReadOnlyList<long> ReadByTheStrictOne => this.features.StateOf<StrictClocks>().Value.Read;

    public IReadOnlyList<long> ReadByTheOther => this.features.StateOf<AnyClocks>().Value.Read;

    public IReadOnlyList<Exception> Errors => this.errors;

    public static TwoFeatures ThrowingErrors() => new(FeaturesInSpecs.ThrowingErrors(Keep));

    public void Create(string item, params long[] clocks) => this.GoTo(this.log.AddRange(clocks.Select(clock => this.Created(clock, item))));

    public void Rename(string item, long clock) => this.GoTo(this.log.Add(this.Renamed(clock, item)));

    public void TakeTheSameEventsAgain() => this.GoTo(this.log);

    public void OpenANewTree(string item, params long[] clocks)
    {
        this.tree = "second";
        this.GoTo(Projector.Empty.AddRange(clocks.Select(clock => this.Created(clock, item))));
    }

    public void LetAReaderOfTheOtherFailOnce()
    {
        var state = this.features.StateOf<AnyClocks>();
        state.StateChanged += FailOnce;

        void FailOnce(object? sender, EventArgs change)
        {
            state.StateChanged -= FailOnce;
            throw new InvalidOperationException("planted in a reader");
        }
    }

    private static void Keep(IFeatureStates states)
    {
        states.Keep(new StrictClocks([], []), static (clocks, domainEvent) => clocks.After(domainEvent));
        states.Keep(new AnyClocks([]), static (clocks, domainEvent) => clocks.After(domainEvent));
    }

    private void GoTo(Projector next)
    {
        this.log = next;
        this.features.Follower.Follow(next);
    }

    private ItemCreated Created(long clock, string item) =>
        new(this.IdOf(clock), Laptop, new EventClock(clock), Action, new ItemId(item), null, null, new Title(item));

    private ItemTitleChanged Renamed(long clock, string item) =>
        new(this.IdOf(clock), Laptop, new EventClock(clock), Action, new ItemId(item), new Title(item));

    private EventId IdOf(long clock) => new($"{this.tree} {clock}");

    private sealed record AnyClocks(ImmutableList<long> Read)
    {
        public AnyClocks After(DomainEvent domainEvent) => new(this.Read.Add(domainEvent.Clock.Value));
    }

    private sealed record StrictClocks(ImmutableHashSet<ItemId> Known, ImmutableList<long> Read)
    {
        public StrictClocks After(DomainEvent domainEvent) => domainEvent switch
        {
            ItemCreated created => new(this.Known.Add(created.ItemId), this.Read.Add(created.Clock.Value)),
            ItemTitleChanged renamed when !this.Known.Contains(renamed.ItemId) => throw new InvalidOperationException("planted for an unknown item"),
            _ => this with { Read = this.Read.Add(domainEvent.Clock.Value) },
        };
    }
}
