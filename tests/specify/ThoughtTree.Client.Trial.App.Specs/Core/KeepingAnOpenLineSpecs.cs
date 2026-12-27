using LambdaTale;
using ThoughtTree.Client.Trial.App.Core;
using ThoughtTree.Client.Trial.App.Specs.Support;

namespace ThoughtTree.Client.Trial.App.Specs.Core;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-041")]
[Trait("ADR", "ADR-002")]
public sealed class KeepingAnOpenLineSpecs
{
    private Writer user = default!;

    [Background]
    public void Background() =>
        "Given a tree with 'Paper' and 'Maps' below 'My ideas'"
            .x(async () => this.user = await Writer.Of("My ideas\n  Paper\n  Maps"));

    [Scenario]
    public void An_open_line_keeps_its_text_when_events_arrive()
    {
        "Given the user is changing 'Paper'"
            .x(() => { this.user.Open("Paper"); this.user.Type("Paper beats"); });

        "When the item is renamed on another device"
            .x(() => this.user.Tree.ArriveRenamed("Paper", "Pencil"));

        "Then the line still holds what the user typed"
            .x(() => this.user.Rows.ShouldBe("My ideas\n  Paper beats|\n  Maps"));
    }

    [Scenario]
    public void An_untouched_line_does_not_undo_a_rename_from_another_device()
    {
        "Given the title of 'Paper' is open, and another device renames it"
            .x(() => { this.user.Open("Paper"); this.user.Tree.ArriveRenamed("Paper", "Pencil"); });

        "When the user leaves the line without typing"
            .x(() => this.user.Leave());

        "Then the item has the name from the other device"
            .x(() => this.user.Rows.ShouldBe("My ideas\n  [Pencil]\n  Maps"));
    }

    [Scenario]
    public void A_new_line_keeps_its_place_when_events_arrive()
    {
        "Given a new line with 'Ink' below 'Paper'"
            .x(() => { this.user.Open("Paper"); this.user.PressEnter(); this.user.Type("Ink"); });

        "When an item arrives on top"
            .x(() => this.user.Tree.ArriveOnTop("News"));

        "Then the line is still below 'Paper'"
            .x(() => this.user.Rows.ShouldBe("News\nMy ideas\n  Paper\n  Ink|\n  Maps"));
    }

    [Scenario]
    public void A_line_whose_item_is_archived_elsewhere_closes_with_its_text_saved()
    {
        "Given the user is changing 'Paper'"
            .x(() => { this.user.Open("Paper"); this.user.Type("Paper beats"); });

        "When the item is archived on another device"
            .x(() => this.user.Tree.ArriveArchived("Paper"));

        "Then no line is open"
            .x(() => this.user.Rows.ShouldBe("My ideas\n  Maps"));

        "And the archived item has the text"
            .x(() => this.user.Tree.Tree.AllItems.Count(item => item.Title.Text == "Paper beats").ShouldBe(1));

        "And the text was saved once"
            .x(() => this.user.Tree.Written.Count.ShouldBe(1));
    }

    [Scenario]
    public void D_94_Going_to_the_background_saves_the_title_and_writing_goes_on()
    {
        "Given the user is changing 'Paper'"
            .x(() => { this.user.Open("Paper"); this.user.Type("Paper beats"); });

        "When the page goes to the background"
            .x(() => this.user.Page.Hide());

        "Then the title is saved"
            .x(() => this.user.Tree.ItemOf("Paper beats").ShouldNotBe(default));

        "And the line is still open"
            .x(() => this.user.Rows.ShouldBe("My ideas\n  Paper beats|\n  Maps"));
    }

    [Scenario]
    public void D_94_Escape_after_the_background_undoes_only_what_came_later()
    {
        "Given a title saved by going to the background, and changed since"
            .x(() => { this.user.Open("Paper"); this.user.Type("Paper beats"); this.user.Page.Hide(); this.user.Type("Paper beats screens"); });

        "When the user presses Escape"
            .x(() => this.user.PressEscape());

        "Then the title is as it was saved"
            .x(() => this.user.Rows.ShouldBe("My ideas\n  [Paper beats]\n  Maps"));
    }

    [Scenario]
    public void D_100_A_new_line_saved_in_the_background_stays_when_it_is_erased()
    {
        "Given a new line with 'Ink' that was saved by going to the background"
            .x(() => { this.user.Open("Paper"); this.user.PressEnter(); this.user.Type("Ink"); this.user.Page.Hide(); });

        "And the user erased it"
            .x(() => this.user.Type(""));

        "When the user leaves the line"
            .x(() => this.user.Leave());

        "Then the item is there without a title"
            .x(() => this.user.Rows.ShouldBe("My ideas\n  Paper\n  []\n  Maps"));
    }

    [Scenario]
    public void D_100_An_empty_new_line_is_not_saved_in_the_background()
    {
        "Given an empty new line below 'Paper'"
            .x(() => { this.user.Open("Paper"); this.user.PressEnter(); });

        "When the page goes to the background"
            .x(() => this.user.Page.Hide());

        "Then no event was written"
            .x(() => this.user.Tree.Written.ShouldBeEmpty());
    }

    [Scenario]
    public void D_94_Writing_ends_when_the_browser_does_not_reopen_the_keyboard()
    {
        "Given an open line, and a browser that refuses to reopen the keyboard"
            .x(() => { this.user.Open("Paper"); this.user.Page.Keyboard = KeyboardAnswer.Refused; });

        "When the user comes back to the page"
            .x(() => this.user.Page.Show());

        "Then no line is open"
            .x(() => this.user.Rows.ShouldBe("My ideas\n  [Paper]\n  Maps"));
    }

    [Scenario]
    public void D_94_Writing_goes_on_when_the_keyboard_is_open_again()
    {
        "Given an open line, and a browser that reopens the keyboard"
            .x(() => { this.user.Open("Paper"); this.user.Page.Keyboard = KeyboardAnswer.Open; });

        "When the user comes back to the page"
            .x(() => this.user.Page.Show());

        "Then the line is still open"
            .x(() => this.user.Rows.ShouldBe("My ideas\n  Paper|\n  Maps"));
    }

    [Scenario]
    public void A_field_that_is_already_gone_changes_nothing()
    {
        "Given Enter moved the user from 'Paper' to a new line with 'Ink'"
            .x(() => { this.user.Open("Paper"); this.user.PressEnter(); this.user.Type("Ink"); });

        "When the browser reports late that the field of 'Paper' was left"
            .x(() => this.user.Tell(new LineLeft(new LineName(this.user.Tree.ItemOf("Paper").Value))));

        "Then the new line is still open"
            .x(() => this.user.Rows.ShouldBe("My ideas\n  Paper\n  Ink|\n  Maps"));
    }
}
