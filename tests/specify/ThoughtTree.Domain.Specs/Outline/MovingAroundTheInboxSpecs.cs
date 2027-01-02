using LambdaTale;
using ThoughtTree.Domain.Graph;
using ThoughtTree.Domain.Specs.Graph;
using ThoughtTree.Testing.Outline;

namespace ThoughtTree.Domain.Specs.Outline;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-066")]
public sealed class MovingAroundTheInboxSpecs
{
    [Scenario]
    public void D_68_The_inbox_has_no_place_to_indent_to()
    {
        Tree tree = default!;
        Place? place = default!;

        "Given 'Ideas' and the inbox"
            .x(() => tree = TreeWithIdeasAndInbox());

        "When the user indents the inbox"
            .x(() => place = MovedInbox(tree, OutlineMoves.Indent));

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
            .x(() => place = MovedInbox(tree, OutlineMoves.MoveUp));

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
            .x(() => place = OutlineMoves.MoveDown(tree, Place.Of(tree, Log.Id("ideas")), Log.Id("ideas")));

        "Then there is no place to move it to"
            .x(() => place.ShouldBeNull());
    }

    private static Tree TreeWithIdeasAndInbox() =>
        Projection.Replay(new Log().Create(1, "ideas", "Ideas").Create(2, "inbox", "Inbox", after: "ideas").MarkInbox(3, "inbox").Events);

    private static Place? MovedInbox(Tree tree, Place.Move move) => move(tree, Place.Of(tree, Log.Id("inbox")), Log.Id("inbox"));
}
