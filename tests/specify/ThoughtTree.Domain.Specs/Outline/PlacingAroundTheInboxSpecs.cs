using LambdaTale;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Domain.Specs.Outline;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-066")]
public sealed class PlacingAroundTheInboxSpecs
{
    [Scenario]
    public void The_end_of_the_top_level_is_before_the_inbox()
    {
        Tree tree = default!;
        Place place = default!;

        "Given 'Ideas', then 'Reading', and the inbox stored between them"
            .x(() => tree = Projection.Replay(new Log().Create(1, "ideas", "Ideas").Create(2, "inbox", "Inbox", after: "ideas")
                .Create(3, "reading", "Reading", after: "inbox").MarkInbox(4, "inbox").Events));

        "When an item is added at the end of the top level"
            .x(() => place = OutlineCommands.EndOf(tree, null));

        "Then it is directly after 'Reading'"
            .x(() => place.ShouldBe(new Place(null, Log.Id("reading"))));
    }

    [Scenario]
    public void D_95_Below_the_inbox_is_its_first_child()
    {
        Tree tree = default!;
        Place place = default!;

        "Given 'Ideas' and the inbox with the child 'Idea'"
            .x(() => tree = Projection.Replay(new Log().Create(1, "ideas", "Ideas").Create(2, "inbox", "Inbox", after: "ideas")
                .Create(3, "idea", "Idea", parent: "inbox").MarkInbox(4, "inbox").Events));

        "When an item is added below the inbox"
            .x(() => place = OutlineCommands.Below(tree, Log.Id("inbox")));

        "Then it is the first place inside the inbox"
            .x(() => place.ShouldBe(new Place(Log.Id("inbox"), null)));
    }

    [Scenario]
    public void D_68_The_inbox_has_no_place_to_indent_to()
    {
        Tree tree = default!;
        Place? place = default!;

        "Given 'Ideas' and the inbox"
            .x(() => tree = TreeWithIdeasAndInbox());

        "When the user indents the inbox"
            .x(() => place = MovedInbox(tree, OutlineCommands.Indented));

        "Then there is no place to move it to"
            .x(() => place.ShouldBeNull());
    }

    [Scenario]
    public void D_68_The_inbox_has_no_place_to_move_up_to()
    {
        Tree tree = default!;
        Place? place = default!;

        "Given 'Ideas' and the inbox"
            .x(() => tree = TreeWithIdeasAndInbox());

        "When the user moves the inbox up"
            .x(() => place = MovedInbox(tree, OutlineCommands.MovedUp));

        "Then there is no place to move it to"
            .x(() => place.ShouldBeNull());
    }

    [Scenario]
    public void The_item_above_the_inbox_has_no_place_to_move_down_to()
    {
        Tree tree = default!;
        Place? place = default!;

        "Given 'Ideas' and the inbox"
            .x(() => tree = TreeWithIdeasAndInbox());

        "When the user moves 'Ideas' down"
            .x(() => place = OutlineCommands.MovedDown(tree, Place.Of(tree, Log.Id("ideas")), Log.Id("ideas")));

        "Then there is no place to move it to"
            .x(() => place.ShouldBeNull());
    }

    private static Tree TreeWithIdeasAndInbox() =>
        Projection.Replay(new Log().Create(1, "ideas", "Ideas").Create(2, "inbox", "Inbox", after: "ideas").MarkInbox(3, "inbox").Events);

    private static Place? MovedInbox(Tree tree, Place.Move move) => move(tree, Place.Of(tree, Log.Id("inbox")), Log.Id("inbox"));
}
