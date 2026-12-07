using LambdaTale;
using ThoughtTree.Domain.Clock;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Domain.Specs.Outline;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-004")]
[Trait("ADR", "ADR-027")]
[Trait("ADR", "ADR-053")]
public sealed class OutlineCommandSpecs
{
    private static readonly DeviceId Device = new("a0000000-0000-0000-0000-000000000001");

    [Scenario]
    public void D_2_Indenting_makes_the_item_the_last_child_of_the_item_above_it()
    {
        Projector log = default!;

        "Given 'Ideas' with the child 'Draft', then 'Sketch' at the top level"
            .x(() => log = Replay(new Log().Create(1, "ideas", "Ideas").Create(2, "draft", "Draft", parent: "ideas").Create(3, "sketch", "Sketch", after: "ideas")));

        "When the user indents 'Sketch'"
            .x(() => log = MoveItem(log, "sketch", OutlineCommands.Indented));

        "Then 'Sketch' is the last child of 'Ideas'"
            .x(() => log.Tree.ToOutline().ShouldBe("- Ideas\n  - Draft\n  - Sketch"));
    }

    [Scenario]
    public void D_2_The_first_item_of_its_level_has_no_place_to_indent_to()
    {
        Projector log = default!;
        Place? place = default!;

        "Given the items 'Ideas' and 'Reading'"
            .x(() => log = Replay(new Log().Create(1, "ideas", "Ideas").Create(2, "reading", "Reading", after: "ideas")));

        "When the user indents 'Ideas'"
            .x(() => place = OutlineCommands.Indented(log.Tree, Place.Of(log.Tree, Log.Id("ideas")), Log.Id("ideas")));

        "Then there is no place to move it to"
            .x(() => place.ShouldBeNull());
    }

    [Scenario]
    public void D_76_Outdenting_places_the_item_directly_after_its_former_parent()
    {
        Projector log = default!;

        "Given 'Ideas' with the children 'Draft' and 'Sketch', then 'Reading'"
            .x(() => log = Replay(new Log().Create(1, "ideas", "Ideas").Create(2, "draft", "Draft", parent: "ideas")
                .Create(3, "sketch", "Sketch", parent: "ideas", after: "draft").Create(4, "reading", "Reading", after: "ideas")));

        "When the user outdents 'Draft'"
            .x(() => log = MoveItem(log, "draft", OutlineCommands.Outdented));

        "Then 'Draft' stands at the top level between 'Ideas' and 'Reading'"
            .x(() => log.Tree.ToOutline().ShouldBe("- Ideas\n  - Sketch\n- Draft\n- Reading"));
    }

    [Scenario]
    public void D_3_An_item_at_the_top_level_has_no_place_to_outdent_to()
    {
        Projector log = default!;
        Place? place = default!;

        "Given the item 'Ideas'"
            .x(() => log = Replay(new Log().Create(1, "ideas", "Ideas")));

        "When the user outdents 'Ideas'"
            .x(() => place = OutlineCommands.Outdented(log.Tree, Place.Of(log.Tree, Log.Id("ideas")), Log.Id("ideas")));

        "Then there is no place to move it to"
            .x(() => place.ShouldBeNull());
    }

    [Scenario]
    public void D_54_Moving_up_and_down_swaps_the_item_with_its_neighbour_on_the_same_level()
    {
        Projector log = default!;

        "Given the items 'Ideas', 'Reading' and 'Travel'"
            .x(() => log = Replay(new Log().Create(1, "ideas", "Ideas").Create(2, "reading", "Reading", after: "ideas").Create(3, "travel", "Travel", after: "reading")));

        "When the user moves 'Travel' up and 'Ideas' down"
            .x(() => log = MoveItem(MoveItem(log, "travel", OutlineCommands.MovedUp), "ideas", OutlineCommands.MovedDown));

        "Then 'Travel' stands first and 'Ideas' after it"
            .x(() => log.Tree.ToOutline().ShouldBe("- Travel\n- Ideas\n- Reading"));
    }

    [Scenario]
    public void D_54_The_last_item_of_its_level_has_no_place_to_move_down_to()
    {
        Projector log = default!;
        Place? place = default!;

        "Given 'Ideas' with the child 'Draft'"
            .x(() => log = Replay(new Log().Create(1, "ideas", "Ideas").Create(2, "draft", "Draft", parent: "ideas")));

        "When the user moves 'Draft' down"
            .x(() => place = OutlineCommands.MovedDown(log.Tree, Place.Of(log.Tree, Log.Id("draft")), Log.Id("draft")));

        "Then there is no place to move it to"
            .x(() => place.ShouldBeNull());
    }

    [Scenario]
    public void D_2_A_line_not_yet_in_the_tree_is_indented_by_the_same_rule()
    {
        Projector log = default!;
        Place? place = default!;

        "Given 'Ideas' with the child 'Draft', and a new line placed after 'Ideas'"
            .x(() => log = Replay(new Log().Create(1, "ideas", "Ideas").Create(2, "draft", "Draft", parent: "ideas")));

        "When the user indents the new line"
            .x(() => place = OutlineCommands.Indented(log.Tree, new Place(null, Log.Id("ideas")), Log.Id("new")));

        "Then its place is under 'Ideas' after 'Draft'"
            .x(() => place.ShouldBe(new Place(Log.Id("ideas"), Log.Id("draft"))));
    }

    [Scenario]
    public void D_95_Add_here_opens_the_line_as_first_child_of_a_selected_item_with_children()
    {
        Projector log = default!;
        Place place = default!;

        "Given 'Ideas' with the child 'Draft', and 'Ideas' selected"
            .x(() => log = Replay(new Log().Create(1, "ideas", "Ideas").Create(2, "draft", "Draft", parent: "ideas")));

        "When the user adds here"
            .x(() => place = OutlineCommands.AddHere(log.Tree, Log.Id("ideas")));

        "Then the new line's place is first under 'Ideas'"
            .x(() => place.ShouldBe(new Place(Log.Id("ideas"), null)));
    }

    [Scenario]
    public void D_95_Add_here_opens_the_line_after_a_selected_item_without_children()
    {
        Projector log = default!;
        Place place = default!;

        "Given 'Ideas' with the child 'Draft', and 'Draft' selected"
            .x(() => log = Replay(new Log().Create(1, "ideas", "Ideas").Create(2, "draft", "Draft", parent: "ideas")));

        "When the user adds here"
            .x(() => place = OutlineCommands.AddHere(log.Tree, Log.Id("draft")));

        "Then the new line's place is under 'Ideas' after 'Draft'"
            .x(() => place.ShouldBe(new Place(Log.Id("ideas"), Log.Id("draft"))));
    }

    [Scenario]
    public void D_95_Add_here_with_nothing_selected_opens_the_line_at_the_end_of_the_top_level()
    {
        Projector log = default!;
        Place place = default!;

        "Given the items 'Ideas' and 'Reading', and nothing selected"
            .x(() => log = Replay(new Log().Create(1, "ideas", "Ideas").Create(2, "reading", "Reading", after: "ideas")));

        "When the user adds here"
            .x(() => place = OutlineCommands.AddHere(log.Tree, selected: null));

        "Then the new line's place is after 'Reading'"
            .x(() => place.ShouldBe(new Place(null, Log.Id("reading"))));
    }

    [Scenario]
    public void The_place_below_an_item_is_after_it_under_the_same_parent()
    {
        Projector log = default!;
        Place place = default!;

        "Given 'Ideas' with the child 'Draft'"
            .x(() => log = Replay(new Log().Create(1, "ideas", "Ideas").Create(2, "draft", "Draft", parent: "ideas")));

        "When the place below 'Draft' is asked for"
            .x(() => place = OutlineCommands.Below(log.Tree, Log.Id("draft")));

        "Then the place is under 'Ideas' after 'Draft'"
            .x(() => place.ShouldBe(new Place(Log.Id("ideas"), Log.Id("draft"))));
    }

    [Scenario]
    public void The_first_child_place_of_an_item_is_before_its_children()
    {
        Place place = default!;

        "When the first child place of 'Ideas' is asked for"
            .x(() => place = OutlineCommands.FirstChildOf(Log.Id("ideas")));

        "Then the place is first under 'Ideas'"
            .x(() => place.ShouldBe(new Place(Log.Id("ideas"), null)));
    }

    [Scenario]
    public void The_end_of_an_item_is_after_its_last_child()
    {
        Projector log = default!;
        Place place = default!;

        "Given 'Ideas' with the children 'Draft' and 'Sketch'"
            .x(() => log = Replay(new Log().Create(1, "ideas", "Ideas").Create(2, "draft", "Draft", parent: "ideas").Create(3, "sketch", "Sketch", parent: "ideas", after: "draft")));

        "When the end of 'Ideas' is asked for"
            .x(() => place = OutlineCommands.EndOf(log.Tree, Log.Id("ideas")));

        "Then the place is under 'Ideas' after 'Sketch'"
            .x(() => place.ShouldBe(new Place(Log.Id("ideas"), Log.Id("sketch"))));
    }

    [Scenario]
    public void The_end_of_the_top_level_is_after_its_last_item()
    {
        Projector log = default!;
        Place place = default!;

        "Given the items 'Ideas' and 'Reading'"
            .x(() => log = Replay(new Log().Create(1, "ideas", "Ideas").Create(2, "reading", "Reading", after: "ideas")));

        "When the end of the top level is asked for"
            .x(() => place = OutlineCommands.EndOf(log.Tree, parent: null));

        "Then the place is after 'Reading'"
            .x(() => place.ShouldBe(new Place(null, Log.Id("reading"))));
    }

    [Scenario]
    public void The_end_of_the_top_level_of_an_empty_tree_is_its_first_place()
    {
        Place place = default!;

        "When the end of the top level of an empty tree is asked for"
            .x(() => place = OutlineCommands.EndOf(Tree.Empty, parent: null));

        "Then the place is first at the top level"
            .x(() => place.ShouldBe(new Place(null, null)));
    }

    [Scenario]
    public void INV_8_A_new_event_is_stamped_after_the_highest_clock_in_the_log_when_the_device_time_is_behind()
    {
        Projector log = default!;
        TreeEvent created = default!;

        "Given a log whose latest event has the clock 500"
            .x(() => log = Replay(new Log().Create(500, "ideas", "Ideas")));

        "When the device, whose time reads 100, writes a new item"
            .x(() => created = OutlineCommands.Create(Stamp.Next(Device, DateTimeOffset.FromUnixTimeMilliseconds(100), log.HighestClock, new EventId("e"), new ActionId("a")),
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
                log = Replay(new Log().Create(1, "ideas", "Ideas").Create(2, "reading", "Reading", after: "ideas"));
                move = OutlineCommands.Move(StampAt(10, "move"), Log.Id("reading"), new Place(null, null));
                log = log.Add(move);
            });

        "When the move is reverted to the place 'Reading' had before"
            .x(() =>
            {
                moveBack = OutlineCommands.MoveBack(StampAt(11, "move-back"), move, new Place(null, Log.Id("ideas")));
                log = log.Add(moveBack);
            });

        "Then 'Reading' is after 'Ideas' again"
            .x(() => log.Tree.ToOutline().ShouldBe("- Ideas\n- Reading"));

        "And the new move names the move it reverts"
            .x(() => moveBack.Reverts.ShouldBe(move.EventId));
    }

    [Scenario]
    public void D_2_Indenting_under_an_item_without_children_makes_it_the_only_child()
    {
        Projector log = default!;

        "Given the items 'Ideas' and 'Sketch'"
            .x(() => log = Replay(new Log().Create(1, "ideas", "Ideas").Create(2, "sketch", "Sketch", after: "ideas")));

        "When the user indents 'Sketch'"
            .x(() => log = MoveItem(log, "sketch", OutlineCommands.Indented));

        "Then 'Sketch' is the only child of 'Ideas'"
            .x(() => log.Tree.ToOutline().ShouldBe("- Ideas\n  - Sketch"));
    }

    [Scenario]
    public void D_54_Moving_the_second_item_up_makes_it_the_first_of_its_level()
    {
        Projector log = default!;

        "Given the items 'Ideas' and 'Reading'"
            .x(() => log = Replay(new Log().Create(1, "ideas", "Ideas").Create(2, "reading", "Reading", after: "ideas")));

        "When the user moves 'Reading' up"
            .x(() => log = MoveItem(log, "reading", OutlineCommands.MovedUp));

        "Then 'Reading' stands first"
            .x(() => log.Tree.ToOutline().ShouldBe("- Reading\n- Ideas"));
    }

    [Scenario]
    public void D_54_Moving_an_item_in_the_middle_down_swaps_it_with_the_one_below()
    {
        Projector log = default!;

        "Given the items 'Ideas', 'Reading' and 'Travel'"
            .x(() => log = Replay(new Log().Create(1, "ideas", "Ideas").Create(2, "reading", "Reading", after: "ideas").Create(3, "travel", "Travel", after: "reading")));

        "When the user moves 'Reading' down"
            .x(() => log = MoveItem(log, "reading", OutlineCommands.MovedDown));

        "Then 'Reading' stands last"
            .x(() => log.Tree.ToOutline().ShouldBe("- Ideas\n- Travel\n- Reading"));
    }

    [Scenario]
    public void D_95_Add_here_in_an_empty_tree_opens_the_line_first_at_the_top_level()
    {
        Place place = default!;

        "When the user adds here in an empty tree"
            .x(() => place = OutlineCommands.AddHere(Tree.Empty, selected: null));

        "Then the new line's place is first at the top level"
            .x(() => place.ShouldBe(new Place(null, null)));
    }

    [Scenario]
    public void INV_8_The_first_event_of_an_empty_log_takes_the_device_time()
    {
        TreeEvent created = default!;

        "When a device whose time reads 100 writes the first item of an empty log"
            .x(() => created = OutlineCommands.Create(Stamp.Next(Device, DateTimeOffset.FromUnixTimeMilliseconds(100), Projector.Empty.HighestClock, new EventId("e"), new ActionId("a")),
                Log.Id("ideas"), new Place(null, null), new Title("Ideas")));

        "Then the event's clock is 100"
            .x(() => created.Clock.ShouldBe(new EventClock(100)));
    }

    private static Projector Replay(Log log) => Projector.Empty.AddRange(log.Events);

    private static Stamp StampAt(long clock, string name) => new(new EventId(name), Device, new EventClock(clock), new ActionId(name));

    private static Projector MoveItem(Projector log, string item, Place.Move move)
    {
        var itemId = Log.Id(item);
        var place = move(log.Tree, Place.Of(log.Tree, itemId), itemId).ShouldNotBeNull();
        var stamp = Stamp.Next(Device, DateTimeOffset.UnixEpoch, log.HighestClock, new EventId($"move-{item}"), new ActionId($"move-{item}"));
        return log.Add(OutlineCommands.Move(stamp, itemId, place));
    }
}
