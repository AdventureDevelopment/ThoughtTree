using ThoughtTree.Domain.Graph;
using ThoughtTree.Domain.Properties.Generators;
using ThoughtTree.Domain.Properties.Support;
using ThoughtTree.Testing.Outline;

namespace ThoughtTree.Domain.Properties.Outline;

[Trait("Intent", "Secure")]
[Trait("ADR", "ADR-066")]
public sealed class MovingTheInboxProperties
{
    [Fact]
    public void D_68_No_command_finds_a_place_to_move_the_inbox_to()
    {
        InboxGen.HistoryWithMarkings.SampleFixed(histories =>
        {
            var tree = Projection.Replay(histories.Events);
            if (tree.Inbox is { } inbox && tree.Find(inbox) is not null)
            {
                var place = Place.Of(tree, inbox);
                OutlineMoves.Indent(tree, place, inbox).ShouldBeNull();
                OutlineMoves.Outdent(tree, place, inbox).ShouldBeNull();
                OutlineMoves.MoveUp(tree, place, inbox).ShouldBeNull();
                OutlineMoves.MoveDown(tree, place, inbox).ShouldBeNull();
            }
        });
    }
}
