using System.Collections.Immutable;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Domain.Specs.Outline;

internal sealed class CollectedClocks
{
    private Projector log = Projector.Empty;
    private ImmutableList<long> clocks = [];
    private ImmutableList<long> handedOutLast = [];

    public IReadOnlyList<long> Clocks => this.clocks;

    public IReadOnlyList<long> HandedOutLast => this.handedOutLast;

    public void Receive(Log received) => this.GoTo(this.log.AddRange(received.Events));

    public void GoBackTo(Log earlier) => this.GoTo(Projector.Empty.AddRange(earlier.Events));

    private void GoTo(Projector next)
    {
        var change = next.ChangeSince(this.log);
        this.clocks = change.Replay(this.clocks, [], WithClock);
        this.handedOutLast = change.Replay(ImmutableList<long>.Empty, [], WithClock);
        this.log = next;
    }

    private static ImmutableList<long> WithClock(ImmutableList<long> collected, DomainEvent domainEvent) => collected.Add(domainEvent.Clock.Value);
}
