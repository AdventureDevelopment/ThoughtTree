using LambdaTale;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Domain.Specs.Outline;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-016")]
public sealed class MissingTextSpecs
{
    [Scenario]
    public void A_title_or_note_change_without_a_value_changes_nothing()
    {
        Log log = default!;
        Tree tree = default!;

        "Given a log that creates 'Ideas' with the note 'memo', then changes its title and its note without giving a value"
            .x(() => log = new Log().CreateWithNote(1, "n", "Ideas", "memo").RenameWithoutValue(2, "n").ChangeNoteWithoutValue(3, "n"));

        "When the tree is rebuilt"
            .x(() => tree = Projection.Replay(log.Events));

        "Then the title is unchanged"
            .x(() => tree.Get(Log.Id("n")).Title.ShouldBe(new Title("Ideas")));

        "And the note is unchanged"
            .x(() => tree.Get(Log.Id("n")).Note.ShouldBe(new Note("memo")));
    }

    [Scenario]
    public void A_new_item_without_a_title_or_note_starts_with_empty_text()
    {
        Log log = default!;
        Tree tree = default!;

        "Given a log that creates an item without a title and without a note"
            .x(() => log = new Log().CreateWithoutText(1, "n"));

        "When the tree is rebuilt"
            .x(() => tree = Projection.Replay(log.Events));

        "Then its title is empty text"
            .x(() => tree.Get(Log.Id("n")).Title.ShouldBe(Title.Empty));

        "And its note is empty text"
            .x(() => tree.Get(Log.Id("n")).Note.ShouldBe(new Note("")));
    }
}
