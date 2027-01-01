using LambdaTale;
using ThoughtTree.Domain.Clock;
using ThoughtTree.Domain.Graph;

namespace ThoughtTree.Domain.Specs.Graph;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-004")]
[Trait("ADR", "ADR-027")]
[Trait("ADR", "ADR-053")]
public sealed class ItemCommandSpecs
{
    private static readonly DeviceId Device = new("a0000000-0000-0000-0000-000000000001");

    [Scenario]
    public void The_place_below_an_item_is_after_it_under_the_same_parent()
    {
        Projector log = default!;
        Place place = default!;

        "Given 'Ideas' with the child 'Draft'"
            .x(() => log = new Log().Create(1, "ideas", "Ideas").Create(2, "draft", "Draft", parent: "ideas").Replay());

        "When the place below 'Draft' is asked for"
            .x(() => place = PlacesInTheTree.Below(log.Tree, Log.Id("draft")));

        "Then the place is under 'Ideas' after 'Draft'"
            .x(() => place.ShouldBe(new Place(Log.Id("ideas"), Log.Id("draft"))));
    }

    [Scenario]
    public void The_first_child_place_of_an_item_is_before_its_children()
    {
        Place place = default!;

        "When the first child place of 'Ideas' is asked for"
            .x(() => place = PlacesInTheTree.FirstChildOf(Log.Id("ideas")));

        "Then the place is first under 'Ideas'"
            .x(() => place.ShouldBe(new Place(Log.Id("ideas"), null)));
    }

    [Scenario]
    public void The_end_of_an_item_is_after_its_last_child()
    {
        Projector log = default!;
        Place place = default!;

        "Given 'Ideas' with the children 'Draft' and 'Sketch'"
            .x(() => log = new Log().Create(1, "ideas", "Ideas").Create(2, "draft", "Draft", parent: "ideas").Create(3, "sketch", "Sketch", parent: "ideas", after: "draft").Replay());

        "When the end of 'Ideas' is asked for"
            .x(() => place = PlacesInTheTree.EndOf(log.Tree, Log.Id("ideas")));

        "Then the place is under 'Ideas' after 'Sketch'"
            .x(() => place.ShouldBe(new Place(Log.Id("ideas"), Log.Id("sketch"))));
    }

    [Scenario]
    public void The_end_of_the_top_level_is_after_its_last_item()
    {
        Projector log = default!;
        Place place = default!;

        "Given the items 'Ideas' and 'Reading'"
            .x(() => log = new Log().Create(1, "ideas", "Ideas").Create(2, "reading", "Reading", after: "ideas").Replay());

        "When the end of the top level is asked for"
            .x(() => place = PlacesInTheTree.EndOf(log.Tree, parent: null));

        "Then the place is after 'Reading'"
            .x(() => place.ShouldBe(new Place(null, Log.Id("reading"))));
    }

    [Scenario]
    public void The_end_of_the_top_level_of_an_empty_tree_is_its_first_place()
    {
        Place place = default!;

        "When the end of the top level of an empty tree is asked for"
            .x(() => place = PlacesInTheTree.EndOf(Tree.Empty, parent: null));

        "Then the place is first at the top level"
            .x(() => place.ShouldBe(new Place(null, null)));
    }

    [Scenario]
    public void INV_8_A_new_event_is_stamped_after_the_highest_clock_in_the_log_when_the_device_time_is_behind()
    {
        Projector log = default!;
        DomainEvent created = default!;

        "Given a log whose latest event has the clock 500"
            .x(() => log = new Log().Create(500, "ideas", "Ideas").Replay());

        "When the device, whose time reads 100, writes a new item"
            .x(() => created = WrittenEvents.Create(Stamp.Next(Device, DateTimeOffset.FromUnixTimeMilliseconds(100), log.HighestClock, new EventId("e"), new ActionId("a")),
                Log.Id("reading"), new Place(null, Log.Id("ideas")), new Title("Reading")));

        "Then the new event's clock comes after 500"
            .x(() => created.Clock.ShouldBe(new EventClock(501)));
    }

    [Scenario]
    [Trait("ADR", "ADR-059")]
    public void Moving_an_item_back_writes_a_new_move_that_names_the_move_it_reverts()
    {
        Projector log = default!;
        ItemMoved move = default!;
        ItemMoved moveBack = default!;

        "Given the items 'Ideas' and 'Reading', and 'Reading' moved up"
            .x(() =>
            {
                log = new Log().Create(1, "ideas", "Ideas").Create(2, "reading", "Reading", after: "ideas").Replay();
                move = WrittenEvents.Move(StampAt(10, "move"), Log.Id("reading"), new Place(null, null));
                log = log.Add(move);
            });

        "When the move is reverted to the place 'Reading' had before"
            .x(() =>
            {
                moveBack = WrittenEvents.MoveBack(StampAt(11, "move-back"), move, new Place(null, Log.Id("ideas")));
                log = log.Add(moveBack);
            });

        "Then 'Reading' is after 'Ideas' again"
            .x(() => log.Tree.ToOutline().ShouldBe("- Ideas\n- Reading"));

        "And the new move names the move it reverts"
            .x(() => moveBack.Reverts.ShouldBe(move.EventId));
    }

    [Scenario]
    public void INV_8_The_first_event_of_an_empty_log_takes_the_device_time()
    {
        DomainEvent created = default!;

        "When a device whose time reads 100 writes the first item of an empty log"
            .x(() => created = WrittenEvents.Create(Stamp.Next(Device, DateTimeOffset.FromUnixTimeMilliseconds(100), Projector.Empty.HighestClock, new EventId("e"), new ActionId("a")),
                Log.Id("ideas"), new Place(null, null), new Title("Ideas")));

        "Then the event's clock is 100"
            .x(() => created.Clock.ShouldBe(new EventClock(100)));
    }

    [Scenario]
    [Trait("ADR", "ADR-072")]
    public void D_151_Writing_a_note_gives_the_item_that_note()
    {
        Projector log = default!;

        "Given the item 'Ideas' without a note"
            .x(() => log = new Log().Create(1, "ideas", "Ideas").Replay());

        "When the user writes the note 'First thoughts'"
            .x(() => log = log.Add(WrittenEvents.ChangeNote(StampAt(2, "note"), Log.Id("ideas"), new Note("First thoughts"))));

        "Then 'Ideas' has the note 'First thoughts'"
            .x(() => log.Tree.Get(Log.Id("ideas")).Note.ShouldBe(new Note("First thoughts")));
    }

    [Scenario]
    [Trait("ADR", "ADR-072")]
    public void D_155_A_new_item_can_start_with_its_title_and_its_note()
    {
        Projector log = default!;

        "Given the item 'Ideas'"
            .x(() => log = new Log().Create(1, "ideas", "Ideas").Replay());

        "When the user creates 'Where it sticks' with the note 'Right after reading' as the first item inside 'Ideas'"
            .x(() => log = log.Add(WrittenEvents.Create(StampAt(2, "split"), Log.Id("sticks"), PlacesInTheTree.FirstChildOf(Log.Id("ideas")),
                new Title("Where it sticks"), new Note("Right after reading"))));

        "Then 'Where it sticks' stands inside 'Ideas'"
            .x(() => log.Tree.ToOutline().ShouldBe("- Ideas\n  - Where it sticks"));

        "And it has the note 'Right after reading'"
            .x(() => log.Tree.Get(Log.Id("sticks")).Note.ShouldBe(new Note("Right after reading")));
    }

    private static Stamp StampAt(long clock, string name) => new(new EventId(name), Device, new EventClock(clock), new ActionId(name));
}
