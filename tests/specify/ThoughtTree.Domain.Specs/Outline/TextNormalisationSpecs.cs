using LambdaTale;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Domain.Specs.Outline;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-029")]
public sealed class TextNormalisationSpecs
{
    private const string AllLineBreaks = "one\r\ntwo\rthree\nfour\u0085five\u2028six\u2029seven\u000Beight\u000Cnine";

    [Scenario]
    public void INV_11_A_title_typed_with_a_combining_accent_is_stored_composed()
    {
        Log log = default!;
        Tree tree = default!;

        "Given a log that creates the item 'Caf\u00E9' typed as 'e' followed by a combining accent"
            .x(() => log = new Log().Create(1, "n", "Cafe\u0301"));

        "When the tree is rebuilt"
            .x(() => tree = Projection.Replay(log.Events));

        "Then the title holds the composed letter"
            .x(() => TitleOf(tree, "n").ShouldBe("Caf\u00E9"));
    }

    [Scenario]
    public void INV_11_A_note_typed_with_a_combining_accent_is_stored_composed()
    {
        Log log = default!;
        Tree tree = default!;

        "Given a log that creates an item and gives it the note 'Caf\u00E9' typed as 'e' followed by a combining accent"
            .x(() => log = new Log().Create(1, "n", "Menu").ChangeNote(2, "n", "Cafe\u0301"));

        "When the tree is rebuilt"
            .x(() => tree = Projection.Replay(log.Events));

        "Then the note holds the composed letter"
            .x(() => NoteOf(tree, "n").ShouldBe("Caf\u00E9"));
    }

    [Scenario]
    public void INV_11_Every_kind_of_line_break_in_a_title_becomes_one_space()
    {
        Log log = default!;
        Tree tree = default!;

        "Given a log that creates an item whose title has a line break of each kind between its words"
            .x(() => log = new Log().Create(1, "n", AllLineBreaks));

        "When the tree is rebuilt"
            .x(() => tree = Projection.Replay(log.Events));

        "Then each line break is one space, a carriage return with a line feed counting as one"
            .x(() => TitleOf(tree, "n").ShouldBe("one two three four five six seven eight nine"));
    }

    [Scenario]
    public void INV_11_A_line_feed_followed_by_a_carriage_return_in_a_title_is_two_line_breaks()
    {
        Log log = default!;
        Tree tree = default!;

        "Given a log that creates an item whose title has a line feed followed by a carriage return"
            .x(() => log = new Log().Create(1, "n", "one\n\rtwo"));

        "When the tree is rebuilt"
            .x(() => tree = Projection.Replay(log.Events));

        "Then the title has two spaces there"
            .x(() => TitleOf(tree, "n").ShouldBe("one  two"));
    }

    [Scenario]
    public void INV_11_Every_kind_of_line_break_in_a_note_becomes_a_line_feed()
    {
        Log log = default!;
        Tree tree = default!;

        "Given a log that gives an item a note with a line break of each kind between its words"
            .x(() => log = new Log().Create(1, "n", "List").ChangeNote(2, "n", AllLineBreaks));

        "When the tree is rebuilt"
            .x(() => tree = Projection.Replay(log.Events));

        "Then each line break is one line feed, a carriage return with a line feed counting as one"
            .x(() => NoteOf(tree, "n").ShouldBe("one\ntwo\nthree\nfour\nfive\nsix\nseven\neight\nnine"));
    }

    [Scenario]
    public void INV_11_An_emoji_sequence_stays_as_written()
    {
        const string family = "\U0001F469\u200D\U0001F469\u200D\U0001F467 \U0001F44D\U0001F3FD";
        Log log = default!;
        Tree tree = default!;

        "Given a log that creates an item whose title is a joined family emoji and a thumbs up with a skin tone"
            .x(() => log = new Log().Create(1, "n", family));

        "When the tree is rebuilt"
            .x(() => tree = Projection.Replay(log.Events));

        "Then the title is unchanged"
            .x(() => TitleOf(tree, "n").ShouldBe(family));
    }

    [Scenario]
    public void INV_11_A_broken_character_in_a_title_becomes_the_replacement_character()
    {
        Log log = default!;
        Tree tree = default!;

        "Given a log that creates an item whose title has half of a character pair with its other half missing"
            .x(() => log = new Log().Create(1, "n", "one\uD800two"));

        "When the tree is rebuilt"
            .x(() => tree = Projection.Replay(log.Events));

        "Then the title holds the replacement character in its place"
            .x(() => TitleOf(tree, "n").ShouldBe("one\uFFFDtwo"));
    }

    [Scenario]
    public void INV_11_A_broken_character_in_a_note_becomes_the_replacement_character()
    {
        Log log = default!;
        Tree tree = default!;

        "Given a log that gives an item a note that starts with the second half of a character pair without the first"
            .x(() => log = new Log().Create(1, "n", "Menu").ChangeNote(2, "n", "\uDC00one"));

        "When the tree is rebuilt"
            .x(() => tree = Projection.Replay(log.Events));

        "Then the note holds the replacement character in its place"
            .x(() => NoteOf(tree, "n").ShouldBe("\uFFFDone"));
    }

    private static string TitleOf(Tree tree, string item) => tree.Find(Log.Id(item))!.Title.Text;

    private static string NoteOf(Tree tree, string item) => tree.Find(Log.Id(item))!.Note.Text;
}
