using ThoughtTree.Domain.Export;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Testing.Export;

public sealed class FollowedExports
{
    private Projector log = Projector.Empty;

    public PastExports Past { get; private set; } = PastExports.Empty;

    public static PastExports StartingOver(Projector log) => After(PastExports.Empty, log.ChangeSince(Projector.Empty));

    public void Receive(DomainEvent domainEvent) => this.GoTo(this.log.Add(domainEvent));

    public void Receive(IEnumerable<DomainEvent> events) => this.GoTo(this.log.AddRange(events));

    private void GoTo(Projector next)
    {
        this.Past = After(this.Past, next.ChangeSince(this.log));
        this.log = next;
    }

    private static PastExports After(PastExports past, EventLogChange change) =>
        change.Replay(past, PastExports.Empty, static (pastSoFar, domainEvent) => pastSoFar.After(domainEvent));
}
