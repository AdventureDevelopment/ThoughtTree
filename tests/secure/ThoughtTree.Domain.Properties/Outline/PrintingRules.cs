using ThoughtTree.Domain.Clock;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Domain.Properties.Outline;

[Trait("Intent", "Secure")]
[Trait("ADR", "ADR-089")]
public sealed class PrintingRules
{
    private const string SecretTitle = "secret-title";
    private const string SecretNote = "secret-note";

    [Fact]
    public void Events_items_and_trees_print_without_titles_or_notes()
    {
        DomainEvent[] events =
        [
            new ItemCreated(new EventId("e1"), new DeviceId("d"), new EventClock(1), new ActionId("a1"), new ItemId("n"), null, null, new Title(SecretTitle), new Note(SecretNote)),
            new ItemTitleChanged(new EventId("e2"), new DeviceId("d"), new EventClock(2), new ActionId("a2"), new ItemId("n"), new Title(SecretTitle)),
            new ItemNoteChanged(new EventId("e3"), new DeviceId("d"), new EventClock(3), new ActionId("a3"), new ItemId("n"), new Note(SecretNote)),
        ];
        var tree = Projection.Replay(events);

        string[] printed = [.. events.Select(domainEvent => domainEvent.ToString()), tree.Find(new ItemId("n"))!.ToString(), tree.ToString()];

        printed.ShouldAllBe(text => !text.Contains(SecretTitle) && !text.Contains(SecretNote));
    }

    [Fact]
    public void Event_log_changes_print_only_how_many_events_they_hand_out()
    {
        var created = Projector.Empty.Add(new ItemCreated(new EventId("e1"), new DeviceId("d"), new EventClock(1), new ActionId("a1"), new ItemId("n"), null, null, new Title(SecretTitle)));
        var renamed = created.Add(new ItemTitleChanged(new EventId("e2"), new DeviceId("d"), new EventClock(2), new ActionId("a2"), new ItemId("n"), new Title(SecretTitle)));

        renamed.ChangeSince(Projector.Empty).ToString().ShouldBe("FromTheStart with 2 events");
        renamed.ChangeSince(created).ToString().ShouldBe("AddedAtTheEnd with 1 events");
    }
}
