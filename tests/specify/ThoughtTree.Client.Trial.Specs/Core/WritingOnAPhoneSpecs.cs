using LambdaTale;
using ThoughtTree.Client.Trial.Specs.Support;

namespace ThoughtTree.Client.Trial.Specs.Core;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-064")]
[Trait("ADR", "ADR-042")]
[Collection(SharedTrialBrowser.Name)]
public sealed class WritingOnAPhoneSpecs(TrialBrowser browser)
{
    private readonly TrialBrowser browser = browser;

    private TrialPhone phone = default!;

    [Background]
    public void Background() =>
        "Given the page with a tree"
            .x(async () => this.phone = await this.browser.OpenAsync());

    [Scenario]
    public void D_91_The_second_tap_gives_the_title_the_keyboard_inside_the_tap()
    {
        var focused = "";

        "Given 'Paper' is selected"
            .x(async () => await this.phone.TapAsync("Paper"));

        "When the user taps it again"
            .x(async () => focused = await this.phone.TapInOneTaskAsync("Paper"));

        "Then the field has the keyboard before the tap is over"
            .x(() => focused.ShouldBe("TEXTAREA"));

        "And the caret stands at the end"
            .x(async () => await this.phone.ShouldHaveTheCaretAtAsync("Paper".Length));

        "And the page reported no error"
            .x(() => this.phone.Errors.ShouldBeEmpty());
    }

    [Scenario]
    public void D_93_Five_lines_written_with_Enter_keep_the_keyboard_and_every_letter()
    {
        "Given the title of 'Paper' is open"
            .x(async () => await this.phone.OpenTitleAsync("Paper"));

        "When the user writes five lines without a pause"
            .x(async () => await this.phone.TypeAsync(" one\ntwo\nthree\nfour\nfive\n"));

        "Then every line is there, and an empty one is open"
            .x(async () => await this.phone.ShouldShowRowsAsync("My ideas", "Paper one", "two", "three", "four", "five", "", "Maps", "Old maps", "Ink"));

        "And the open one has the keyboard"
            .x(async () => await this.phone.ShouldHaveTheKeyboardAsync());

        "And the page reported no error"
            .x(() => this.phone.Errors.ShouldBeEmpty());
    }

    [Scenario]
    public void The_caret_stays_where_the_user_types()
    {
        "Given the caret after 'Pa' in 'Paper'"
            .x(async () =>
            {
                await this.phone.OpenTitleAsync("Paper");
                await this.phone.PlaceCaretAsync(2);
            });

        "When the user types 'xyz'"
            .x(async () => await this.phone.TypeAsync("xyz"));

        "Then the letters stand together"
            .x(async () => await this.phone.ShouldWriteAsync("Paxyzper"));

        "And the caret stands behind them"
            .x(async () => await this.phone.ShouldHaveTheCaretAtAsync(5));
    }

    [Scenario]
    public void Composed_text_is_neither_lost_nor_doubled()
    {
        "Given the title of 'Paper' is open"
            .x(async () => await this.phone.OpenTitleAsync("Paper"));

        "When a keyboard composes a word in steps, and ends it"
            .x(async () => await this.phone.ComposeAsync(" b", " be", " beats"));

        "Then the word is there once"
            .x(async () => await this.phone.ShouldWriteAsync("Paper beats"));
    }

    [Scenario]
    public void D_94_Escape_brings_back_the_title()
    {
        "Given the user changed 'Paper'"
            .x(async () =>
            {
                await this.phone.OpenTitleAsync("Paper");
                await this.phone.TypeAsync(" beats");
            });

        "When the user presses Escape"
            .x(async () => await this.phone.PressAsync("Escape"));

        "Then the title is as it was"
            .x(async () => await this.phone.ShouldShowRowsAsync("My ideas", "Paper", "Maps", "Old maps", "Ink"));
    }

    [Scenario]
    public void D_100_A_tap_below_an_empty_new_line_reaches_the_row_the_user_sees()
    {
        "Given an empty new line below 'Paper'"
            .x(async () =>
            {
                await this.phone.OpenTitleAsync("Paper");
                await this.phone.PressAsync("Enter");
            });

        "When the user taps 'Maps'"
            .x(async () => await this.phone.TapAsync("Maps"));

        "Then the empty line is gone"
            .x(async () => await this.phone.ShouldShowRowsAsync("My ideas", "Paper", "Maps", "Old maps", "Ink"));

        "And 'Maps' is selected"
            .x(async () => await this.phone.ShouldSelectAsync("Maps"));
    }

    [Scenario]
    public void D_94_Leaving_the_field_saves_the_title()
    {
        "Given the user changed 'Paper'"
            .x(async () =>
            {
                await this.phone.OpenTitleAsync("Paper");
                await this.phone.TypeAsync(" beats");
            });

        "When the user taps the name of the tree"
            .x(async () => await this.phone.TapTreeNameAsync());

        "Then the title is changed and nothing is being written"
            .x(async () => await this.phone.ShouldShowRowsAsync("My ideas", "Paper beats", "Maps", "Old maps", "Ink"));

        "And the field is gone"
            .x(async () => await this.phone.ShouldNotBeWritingAsync());
    }

    [Scenario]
    public void An_open_line_keeps_text_and_keyboard_when_an_item_arrives()
    {
        "Given the user is changing 'Paper'"
            .x(async () =>
            {
                await this.phone.OpenTitleAsync("Paper");
                await this.phone.TypeAsync(" beats");
            });

        "When an item arrives on top"
            .x(async () => await this.phone.ArriveAsync("ArriveOnTop", "News"));

        "Then the line stands where it stood"
            .x(async () => await this.phone.ShouldShowRowsAsync("News", "My ideas", "", "Maps", "Old maps", "Ink"));

        "And holds its text"
            .x(async () => await this.phone.ShouldWriteAsync("Paper beats"));

        "And the keyboard"
            .x(async () => await this.phone.ShouldHaveTheKeyboardAsync());
    }

    [Scenario]
    public void An_open_line_keeps_the_keyboard_when_its_row_moves()
    {
        "Given the user is changing 'Ink'"
            .x(async () =>
            {
                await this.phone.OpenTitleAsync("Ink");
                await this.phone.TypeAsync("pot");
            });

        "When 'Ink' is moved to the top on another device"
            .x(async () => await this.phone.ArriveAsync("ArriveMovedToTheTop", "Ink"));

        "Then the line stands at the top"
            .x(async () => await this.phone.ShouldShowRowsAsync("", "My ideas", "Paper", "Maps", "Old maps"));

        "And holds its text"
            .x(async () => await this.phone.ShouldWriteAsync("Inkpot"));

        "And the keyboard"
            .x(async () => await this.phone.ShouldHaveTheKeyboardAsync());
    }

    [Scenario]
    public void D_94_The_background_saves_the_title_and_the_field_stays()
    {
        "Given the user is changing 'Paper'"
            .x(async () =>
            {
                await this.phone.OpenTitleAsync("Paper");
                await this.phone.TypeAsync(" beats");
            });

        "When the page goes to the background"
            .x(async () => await this.phone.HideAsync());

        "Then the field is still there with its text"
            .x(async () => await this.phone.ShouldWriteAsync("Paper beats"));

        "When the user comes back, and no keyboard opens on the phone"
            .x(async () => await this.phone.ShowAsync());

        "Then writing ends with the title saved"
            .x(async () => await this.phone.ShouldShowRowsAsync("My ideas", "Paper beats", "Maps", "Old maps", "Ink"));

        "And the field is gone"
            .x(async () => await this.phone.ShouldNotBeWritingAsync());
    }

    [Scenario]
    public void D_91_Enter_on_a_selected_row_opens_its_title()
    {
        "Given the keyboard is on the row 'Paper', and it is selected"
            .x(async () => await this.phone.SelectByKeyboardAsync("Paper"));

        "When the user presses Enter"
            .x(async () => await this.phone.PressAsync("Enter"));

        "Then its title is being written, without a line break"
            .x(async () => await this.phone.ShouldWriteAsync("Paper"));

        "And the field has the keyboard"
            .x(async () => await this.phone.ShouldHaveTheKeyboardAsync());
    }
}
