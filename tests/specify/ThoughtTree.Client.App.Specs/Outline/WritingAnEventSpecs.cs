using LambdaTale;
using ThoughtTree.Client.App.General;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Domain.Clock;
using ThoughtTree.Domain.Outline;
using ThoughtTree.Testing;

namespace ThoughtTree.Client.App.Specs.Outline;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-002")]
public sealed class WritingAnEventSpecs
{
    [Scenario]
    public void An_event_that_does_not_carry_the_stamp_it_was_given_is_refused()
    {
        var tree = new TreeInMemory(new SpecClock(), new CountingIds());
        Stamp first = default!;
        Exception? refusal = null;

        "Given a tree in which 'Ideas' was written with the first stamp"
            .x(() => Write(tree, stamp => Ideas(first = stamp)));

        "When another event is written with the first stamp again"
            .x(() => refusal = Record.Exception(() => Write(tree, _ => Ideas(first))));

        "Then it is refused, instead of being left out unnoticed"
            .x(() => refusal.ShouldBeOfType<ArgumentException>());
    }

    private static void Write(ITreeWriting tree, Func<Stamp, TreeEvent> command) => tree.Write(command);

    private static ItemCreated Ideas(Stamp stamp) => OutlineCommands.Create(stamp, new ItemId("ideas"), new Place(null, null), new Title("Ideas"));
}
