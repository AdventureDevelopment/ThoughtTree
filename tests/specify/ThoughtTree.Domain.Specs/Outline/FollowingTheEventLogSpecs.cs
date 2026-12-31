using LambdaTale;

namespace ThoughtTree.Domain.Specs.Outline;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-002")]
[Trait("ADR", "ADR-014")]
public sealed class FollowingTheEventLogSpecs
{
    [Scenario]
    public void An_event_that_arrives_late_starts_the_collecting_over()
    {
        var collected = new CollectedClocks();

        "Given the events with the clocks 1 and 7 collected"
            .x(() => collected.Receive(new Log().Create(1, "ideas", "Ideas").Rename(7, "ideas", "Plans")));

        "When an event with the clock 5 arrives from the phone"
            .x(() => collected.Receive(new Log(Log.Phone).ChangeNote(5, "ideas", "First")));

        "Then each event is collected once, in the agreed order"
            .x(() => collected.Clocks.ShouldBe([1, 5, 7]));
    }

    [Scenario]
    public void A_shorter_event_log_than_before_starts_the_collecting_over()
    {
        var collected = new CollectedClocks();

        "Given the events with the clocks 1 and 7 collected"
            .x(() => collected.Receive(new Log().Create(1, "ideas", "Ideas").Rename(7, "ideas", "Plans")));

        "When the event log is one with only the clock 1"
            .x(() => collected.GoBackTo(new Log().Create(1, "ideas", "Ideas")));

        "Then only that event is collected"
            .x(() => collected.Clocks.ShouldBe([1]));
    }

    [Scenario]
    public void An_event_that_arrives_in_order_is_the_only_one_handed_out()
    {
        var collected = new CollectedClocks();

        "Given the events with the clocks 1 and 7 collected"
            .x(() => collected.Receive(new Log().Create(1, "ideas", "Ideas").Rename(7, "ideas", "Plans")));

        "When an event with the clock 9 arrives from the phone"
            .x(() => collected.Receive(new Log(Log.Phone).ChangeNote(9, "ideas", "First")));

        "Then only that event is handed out"
            .x(() => collected.HandedOutLast.ShouldBe([9]));
    }

    [Scenario]
    public void An_event_log_that_did_not_change_hands_out_nothing()
    {
        var collected = new CollectedClocks();

        "Given the events with the clocks 1 and 7 collected"
            .x(() => collected.Receive(new Log().Create(1, "ideas", "Ideas").Rename(7, "ideas", "Plans")));

        "When the same events arrive again"
            .x(() => collected.Receive(new Log().Create(1, "ideas", "Ideas").Rename(7, "ideas", "Plans")));

        "Then no event is handed out"
            .x(() => collected.HandedOutLast.ShouldBeEmpty());
    }
}
