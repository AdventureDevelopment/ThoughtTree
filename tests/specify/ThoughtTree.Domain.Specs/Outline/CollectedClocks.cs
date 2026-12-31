using System.Collections.Immutable;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Domain.Specs.Outline;

internal sealed class CollectedClocks
{
    private Projector log = Projector.Empty;
    private ImmutableList<long> clocks = [];

    public IReadOnlyList<long> Clocks => this.clocks;

    public void Receive(Log received) => this.GoTo(this.log.AddRange(received.Events));

    public void GoBackTo(Log earlier) => this.GoTo(Projector.Empty.AddRange(earlier.Events));

    private void GoTo(Projector next)
    {
        this.clocks = next.ChangeSince(this.log).Replay(this.clocks, [], (collected, treeEvent) => collected.Add(treeEvent.Clock.Value));
        this.log = next;
    }
}
