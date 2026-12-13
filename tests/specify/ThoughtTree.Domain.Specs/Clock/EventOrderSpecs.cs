using LambdaTale;
using ThoughtTree.Domain.Clock;
using ThoughtTree.Domain.Outline;
using ThoughtTree.Domain.Specs.Outline;

namespace ThoughtTree.Domain.Specs.Clock;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-014")]
public sealed class EventOrderSpecs
{
    private static DateTimeOffset At(long milliseconds) => DateTimeOffset.FromUnixTimeMilliseconds(milliseconds);

    [Scenario]
    public void INV_8_A_new_event_gets_the_current_time_when_the_log_is_older()
    {
        EventClock stamp = default!;

        "When a device writes a new event while its log holds an event from one second ago"
            .x(() => stamp = HybridClock.Next(now: At(10_000), highestInLog: new EventClock(9_000)));

        "Then the event carries the current time"
            .x(() => stamp.ShouldBe(new EventClock(10_000)));
    }

    [Scenario]
    public void INV_8_A_new_event_counts_on_by_one_when_the_log_is_equal_or_ahead()
    {
        EventClock sameTime = default!;
        EventClock ahead = default!;

        "When a device writes a new event while its log holds an event stamped with the current time"
            .x(() => sameTime = HybridClock.Next(now: At(10_000), highestInLog: new EventClock(10_000)));

        "And it writes one while the log holds an event from a clock three days ahead"
            .x(() => ahead = HybridClock.Next(now: At(10_000), highestInLog: new EventClock(10_000 + 259_200_000)));

        "Then the new event comes one after the logged one"
            .x(() => sameTime.ShouldBe(new EventClock(10_001)));

        "And the event after a far-ahead clock counts on from that clock instead of being rejected"
            .x(() => ahead.ShouldBe(new EventClock(10_000 + 259_200_000 + 1)));
    }

    [Scenario]
    public void A_device_with_an_empty_log_uses_the_current_time()
    {
        EventClock stamp = default!;

        "When a device with an empty log writes its first event"
            .x(() => stamp = HybridClock.Next(now: At(5), highestInLog: null));

        "Then the event carries the current time"
            .x(() => stamp.ShouldBe(new EventClock(5)));
    }

    [Scenario]
    public void Events_are_ordered_by_clock_and_then_by_event_id()
    {
        var events = new List<EventKey>();
        List<EventKey> ordered = default!;

        "Given events with equal and different clocks"
            .x(() =>
            {
                events.Add(new EventKey(new EventClock(8), new EventId("e1")));
                events.Add(new EventKey(new EventClock(7), new EventId("e3")));
                events.Add(new EventKey(new EventClock(7), new EventId("e2")));
                events.Add(new EventKey(new EventClock(6), new EventId("e4")));
            });

        "When the events are put in the agreed order"
            .x(() => ordered = events.Order(EventKey.Comparer).ToList());

        "Then they run by clock, then by event id"
            .x(() => ordered.Select(key => key.EventId.Value).ShouldBe(["e4", "e2", "e3", "e1"]));
    }

    [Scenario]
    public void The_device_does_not_decide_the_order_of_events_with_equal_clocks()
    {
        Log laptop = default!;
        Log phone = default!;
        Tree tree = default!;

        "Given the item 'Note', renamed at the same clock on the laptop with event id 'e2' and on the phone with 'e1'"
            .x(() =>
            {
                laptop = new Log(Log.Laptop).Create(1, "n", "Note").Rename(7, "n", "From the laptop", eventId: "e2");
                phone = new Log(Log.Phone).Rename(7, "n", "From the phone", eventId: "e1");
            });

        "When the tree is rebuilt"
            .x(() => tree = Projection.Replay([.. phone.Events, .. laptop.Events]));

        "Then the laptop's rename wins, because its event id is higher, although the laptop's device id sorts first"
            .x(() => tree.ToOutline().ShouldBe("- From the laptop"));
    }

    [Scenario]
    public void Event_ids_are_compared_as_text_ordinal()
    {
        Log log = default!;
        Tree tree = default!;

        "Given the item 'Note', renamed twice at the same clock, with event ids that start with 'a' and with 'B'"
            .x(() => log = new Log().Create(1, "n", "Note")
                .Rename(7, "n", "Named by a", eventId: "a0000000-0000-0000-0000-000000000001")
                .Rename(7, "n", "Named by B", eventId: "B0000000-0000-0000-0000-000000000002"));

        "When the tree is rebuilt"
            .x(() => tree = Projection.Replay(log.Events));

        "Then the rename with 'a' wins, because an upper-case letter sorts before a lower-case one in ordinal order"
            .x(() => tree.ToOutline().ShouldBe("- Named by a"));
    }
}
