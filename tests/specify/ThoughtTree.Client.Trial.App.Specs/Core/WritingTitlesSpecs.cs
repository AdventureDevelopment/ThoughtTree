using LambdaTale;
using ThoughtTree.Client.Trial.App.Specs.Support;

namespace ThoughtTree.Client.Trial.App.Specs.Core;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-041")]
[Trait("ADR", "ADR-053")]
public sealed class WritingTitlesSpecs
{
    private const string Tree = "My ideas\n  Paper\n  Maps";

    private static readonly string[] Chain = ["One", "Two", "Three"];

    private Writer user = default!;

    [Background]
    public void Background() =>
        "Given a tree with 'Paper' and 'Maps' below 'My ideas'"
            .x(async () => this.user = await Writer.Of(Tree));

    [Scenario]
    public void D_91_A_first_tap_selects_the_item()
    {
        "When the user taps 'Paper'"
            .x(() => this.user.Tap("Paper"));

        "Then 'Paper' is selected and nothing is being written"
            .x(() => this.user.Rows.ShouldBe("My ideas\n  [Paper]\n  Maps"));
    }

    [Scenario]
    public void D_91_A_second_tap_opens_the_title()
    {
        "Given 'Paper' is selected"
            .x(() => this.user.Tap("Paper"));

        "When the user taps 'Paper' again"
            .x(() => this.user.Tap("Paper"));

        "Then its title is being written"
            .x(() => this.user.Rows.ShouldBe("My ideas\n  Paper|\n  Maps"));
    }

    [Scenario]
    public void D_93_Enter_saves_the_title_and_opens_a_new_line_below()
    {
        "Given the user changed 'Paper' to 'Paper beats screens'"
            .x(() => { this.user.Open("Paper"); this.user.Type("Paper beats screens"); });

        "When the user presses Enter"
            .x(() => this.user.PressEnter());

        "Then the title is changed, and an empty line is open below it"
            .x(() => this.user.Rows.ShouldBe("My ideas\n  Paper beats screens\n  |\n  Maps"));
    }

    [Scenario]
    public void D_93_The_new_line_opens_below_everything_inside_the_item()
    {
        "Given the title of 'My ideas', which has items inside, is open"
            .x(() => this.user.Open("My ideas"));

        "When the user presses Enter"
            .x(() => this.user.PressEnter());

        "Then the new line is at the level of 'My ideas', after what is inside it"
            .x(() => this.user.Rows.ShouldBe("My ideas\n  Paper\n  Maps\n|"));
    }

    [Scenario]
    public void D_93_Titles_written_one_after_the_other_keep_their_order()
    {
        "Given the title of 'Paper' is open"
            .x(() => { this.user.Open("Paper"); this.user.PressEnter(); });

        "When the user writes 'One', 'Two' and 'Three', each with Enter"
            .x(() =>
            {
                foreach (var title in Chain)
                {
                    this.user.Type(title);
                    this.user.PressEnter();
                }
            });

        "Then they stand below 'Paper' in this order, and the next line is open"
            .x(() => this.user.Rows.ShouldBe("My ideas\n  Paper\n  One\n  Two\n  Three\n  |\n  Maps"));
    }

    [Scenario]
    [InlineData("Pa\nper", "Paper")]
    [InlineData("Paperwork\n", "Paperwork")]
    public void D_93_A_line_break_counts_as_Enter(string typed, string title)
    {
        "Given the title of 'Paper' is open"
            .x(() => this.user.Open("Paper"));

        "When the keyboard sends a line break"
            .x(() => this.user.Type(typed));

        "Then the whole title is kept, and the next line is open"
            .x(() => this.user.Rows.ShouldBe($"My ideas\n  {title}\n  |\n  Maps"));
    }

    [Scenario]
    [Trait("ADR", "ADR-029")]
    public void Line_breaks_in_pasted_text_become_spaces()
    {
        "Given the title of 'Paper' is open"
            .x(() => this.user.Open("Paper"));

        "When the user pastes two lines"
            .x(() => this.user.Type("Paper\nand pencil"));

        "Then the title is still being written, on one line"
            .x(() => this.user.Rows.ShouldBe("My ideas\n  Paper and pencil|\n  Maps"));
    }

    [Scenario]
    public void D_100_An_empty_new_line_disappears_when_the_user_leaves_it()
    {
        "Given an empty new line below 'Paper'"
            .x(() => { this.user.Open("Paper"); this.user.PressEnter(); });

        "When the user leaves the line"
            .x(() => this.user.Leave());

        "Then the line is gone, and 'Paper' is selected"
            .x(() => this.user.Rows.ShouldBe("My ideas\n  [Paper]\n  Maps"));

        "And no event was written"
            .x(() => this.user.Tree.Written.ShouldBeEmpty());
    }

    [Scenario]
    public void D_100_Enter_in_an_empty_new_line_ends_the_chain()
    {
        "Given an empty new line below 'Paper'"
            .x(() => { this.user.Open("Paper"); this.user.PressEnter(); });

        "When the user presses Enter"
            .x(() => this.user.PressEnter());

        "Then the line is gone, and 'Paper' is selected"
            .x(() => this.user.Rows.ShouldBe("My ideas\n  [Paper]\n  Maps"));
    }

    [Scenario]
    public void D_100_Erasing_the_title_of_an_item_keeps_the_item()
    {
        "Given the user erased the title of 'My ideas'"
            .x(() => { this.user.Open("My ideas"); this.user.Type(""); });

        "When the user leaves the line"
            .x(() => this.user.Leave());

        "Then the item is there without a title, with everything inside it"
            .x(() => this.user.Rows.ShouldBe("[]\n  Paper\n  Maps"));
    }

    [Scenario]
    public void D_94_Escape_brings_back_the_title()
    {
        "Given the user changed 'Paper'"
            .x(() => { this.user.Open("Paper"); this.user.Type("Something else"); });

        "When the user presses Escape"
            .x(() => this.user.PressEscape());

        "Then the title is as it was"
            .x(() => this.user.Rows.ShouldBe("My ideas\n  [Paper]\n  Maps"));

        "And no event was written"
            .x(() => this.user.Tree.Written.ShouldBeEmpty());
    }

    [Scenario]
    public void D_94_Leaving_the_line_saves_the_title()
    {
        "Given the user changed 'Paper'"
            .x(() => { this.user.Open("Paper"); this.user.Type("Pencil"); });

        "When the user leaves the line"
            .x(() => this.user.Leave());

        "Then the title is changed"
            .x(() => this.user.Rows.ShouldBe("My ideas\n  [Pencil]\n  Maps"));
    }

    [Scenario]
    public void D_94_Tapping_another_item_saves_the_title()
    {
        "Given the user changed 'Paper'"
            .x(() => { this.user.Open("Paper"); this.user.Type("Pencil"); });

        "When the user taps 'Maps'"
            .x(() => this.user.Tap("Maps"));

        "Then the title is changed, and 'Maps' is selected"
            .x(() => this.user.Rows.ShouldBe("My ideas\n  Pencil\n  [Maps]"));
    }

    [Scenario]
    public void An_unchanged_title_writes_no_event()
    {
        "Given the title of 'Paper' is open"
            .x(() => this.user.Open("Paper"));

        "When the user leaves the line"
            .x(() => this.user.Leave());

        "Then no event was written"
            .x(() => this.user.Tree.Written.ShouldBeEmpty());
    }

    [Scenario]
    [Trait("ADR", "ADR-088")]
    public void The_next_line_is_open_before_the_title_is_stored()
    {
        "Given storing takes a while"
            .x(() => this.user.Tree.Storing = new TaskCompletionSource());

        "And the title of 'Paper' is open"
            .x(() => this.user.Open("Paper"));

        "When the user changes it and presses Enter"
            .x(() => this.user.Type("Paperclip\n"));

        "Then the next line is open"
            .x(() => this.user.Rows.ShouldBe("My ideas\n  Paperclip\n  |\n  Maps"));
    }
}
