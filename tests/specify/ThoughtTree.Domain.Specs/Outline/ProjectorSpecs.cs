using LambdaTale;
using ThoughtTree.Domain.Outline;
using ThoughtTree.Testing.Outline;

namespace ThoughtTree.Domain.Specs.Outline;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-002")]
public sealed class ProjectorSpecs
{
    [Scenario]
    public void INV_7_Events_that_arrive_in_order_are_applied_one_at_a_time()
    {
        Log log = default!;
        Projector projector = default!;

        "Given a log of creates, a rename, a move and an archive"
            .x(() => log = new Log().Create(1, "a", "A").Create(2, "b", "B").Rename(3, "a", "A2")
                .Move(4, "b", "a").Archive(5, "b"));

        "When the device applies the events one at a time in agreed order"
            .x(() => projector = Projector.Empty.TakingOneAtATime(log.Events));

        "Then its tree is the tree rebuilt from the whole log"
            .x(() => TreeText.Full(projector.Tree).ShouldBe(TreeText.Full(Projection.Replay(log.Events))));
    }

    [Scenario]
    public void INV_7_An_event_that_belongs_before_the_applied_ones_takes_its_place_in_the_agreed_order()
    {
        Log late = default!;
        Log early = default!;
        Projector projector = default!;

        "Given a device that has applied a rename of 'a' at clock 5"
            .x(() =>
            {
                early = new Log().Create(1, "a", "A").Rename(5, "a", "Later title");
                projector = Projector.Empty.TakingOneAtATime(early.Events);
            });

        "When a rename of 'a' with clock 2 arrives from another device"
            .x(() =>
            {
                late = new Log(Log.Phone).Rename(2, "a", "Earlier title");
                projector = projector.Add(late.Events[0]);
            });

        "Then the later rename still wins, as when the tree is rebuilt from both logs"
            .x(() =>
            {
                projector.Tree.ToOutline().ShouldBe("- Later title");
                TreeText.Full(projector.Tree).ShouldBe(TreeText.Full(Projection.Replay([.. early.Events, .. late.Events])));
            });
    }

    [Scenario]
    public void INV_7_An_event_the_projector_already_has_changes_nothing()
    {
        Log log = default!;
        Projector once = default!;
        Projector twice = default!;

        "Given a device that has applied one event"
            .x(() =>
            {
                log = new Log().Create(1, "a", "A");
                once = Projector.Empty.Add(log.Events[0]);
            });

        "When the same event arrives again"
            .x(() => twice = once.Add(log.Events[0]));

        "Then the tree is the same"
            .x(() => TreeText.Full(twice.Tree).ShouldBe(TreeText.Full(once.Tree)));
    }

    [Scenario]
    public void INV_6_A_kept_projector_plus_the_events_it_has_not_seen_gives_the_tree_of_a_full_replay()
    {
        Log log = default!;
        Projector kept = default!;
        Projector resumed = default!;

        "Given a log of five events and a tree the device kept after the first three"
            .x(() =>
            {
                log = new Log().Create(1, "a", "A").Create(2, "b", "B", parent: "a").Rename(3, "a", "A2")
                    .Move(4, "b", null).Archive(5, "a");
                kept = Projector.Empty.TakingOneAtATime(log.Events.Take(3));
            });

        "When the device goes on from the kept tree with the events it has not seen, in reverse order"
            .x(() => resumed = kept.TakingOneAtATime(log.Events.Skip(3).Reverse()));

        "Then the tree is the tree rebuilt from the whole log"
            .x(() => TreeText.Full(resumed.Tree).ShouldBe(TreeText.Full(Projection.Replay(log.Events))));
    }

    [Scenario]
    public void INV_6_A_kept_projector_does_not_change_when_the_app_goes_on_from_it()
    {
        Projector kept = default!;

        "Given a kept tree with one item"
            .x(() => kept = Projector.Empty.Add(new Log().Create(1, "a", "A").Events[0]));

        "When the device applies a rename to it"
            .x(() => _ = kept.Add(new Log(Log.Phone).Rename(2, "a", "Changed").Events[0]));

        "Then the kept tree still shows the old title"
            .x(() => kept.Tree.ToOutline().ShouldBe("- A"));
    }

    [Scenario]
    public void INV_7_A_batch_of_late_events_from_a_sync_takes_its_place_in_the_agreed_order()
    {
        Log laptop = default!;
        Log phone = default!;
        Projector projector = default!;

        "Given a device that has applied the laptop's events up to clock 9"
            .x(() =>
            {
                laptop = new Log().Create(1, "a", "A").Create(3, "b", "B", after: "a").Rename(9, "a", "A from the laptop");
                projector = Projector.Empty.TakingOneAtATime(laptop.Events);
            });

        "When the phone syncs its events with clocks 2, 4 and 6 as one batch"
            .x(() =>
            {
                phone = new Log(Log.Phone)
                    .Create(2, "c", "C").Move(4, "b", "c").Rename(6, "a", "A from the phone");
                projector = projector.AddRange(phone.Events);
            });

        "Then the tree is the tree rebuilt from both logs"
            .x(() => TreeText.Full(projector.Tree).ShouldBe(TreeText.Full(Projection.Replay([.. laptop.Events, .. phone.Events]))));
    }
}
