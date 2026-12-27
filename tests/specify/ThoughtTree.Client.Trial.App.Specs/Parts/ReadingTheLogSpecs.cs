using System.Text.RegularExpressions;
using LambdaTale;
using ThoughtTree.Client.Trial.App.Parts.Logging;
using ThoughtTree.Client.Trial.App.Specs.Support;

namespace ThoughtTree.Client.Trial.App.Specs.Parts;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-051")]
[Trait("ADR", "ADR-089")]
public sealed partial class ReadingTheLogSpecs
{
    private Writer user = default!;

    [Background]
    public void Background() =>
        "Given a tree with one item"
            .x(async () => this.user = await Writer.Of("Paper"));

    [Scenario]
    public void D_205_A_tap_is_a_line_with_time_who_area_and_name()
    {
        "Given the page has been open for one and a half seconds"
            .x(() => this.user.Clock.Advance(TimeSpan.FromSeconds(1.5)));

        "When the user taps the item"
            .x(() => this.user.Tap("Paper"));

        "Then the log starts with that tap, and tells when the answer was drawn"
            .x(() => this.user.Log.ShouldBe("1.500 user core item-selected\n1.500 app core page-drawn"));
    }

    [Scenario]
    public void D_205_Changes_of_the_tree_are_told_by_number_and_origin()
    {
        "When an item arrives from another device"
            .x(() => this.user.Tree.ArriveOnTop("News"));

        "Then the log tells how many events came, and from where"
            .x(() => this.user.Log.ShouldBe("0.000 app core tree-changed events=1 origin=arrived"));
    }

    [Scenario]
    public void D_205_The_log_never_holds_what_was_typed()
    {
        "Given the title of the item is open"
            .x(() => this.user.Open("Paper"));

        "When the user writes 'Secret' and presses Enter"
            .x(() => this.user.Type("Secret Paper"));

        "Then no part of it is in the log"
            .x(() => this.user.Log.ShouldNotContain("Secret"));

        "And no title of the tree either"
            .x(() => this.user.Log.ShouldNotContain("Paper"));
    }

    [Scenario]
    public void D_205_The_log_holds_no_ids_and_no_date()
    {
        "Given the title of the item is open"
            .x(() => this.user.Open("Paper"));

        "When the user presses Enter"
            .x(() => this.user.Type("Papers\n"));

        "Then every line is made of known words and small numbers"
            .x(() => this.user.Log.Split('\n').ShouldAllBe(line => LineForm().IsMatch(line)));
    }

    [Scenario]
    public void Copying_the_log_hands_its_text_to_the_clipboard()
    {
        "Given the user tapped the item"
            .x(() => this.user.Tap("Paper"));

        "When the user copies the log"
            .x(() => this.user.Tell(new LogCopyAsked()));

        "Then the clipboard holds the lines"
            .x(() => this.user.Clipboard.Copied.ShouldStartWith("0.000 user core item-selected\n"));

        "And the button says so"
            .x(() => this.user.LogCopy.ShouldBe(LogCopy.Made));
    }

    [Scenario]
    public void A_refused_copy_is_not_called_copied()
    {
        "Given a browser that refuses the clipboard"
            .x(() => this.user.Clipboard.Answer = ClipboardAnswer.Refused);

        "When the user copies the log"
            .x(() => this.user.Tell(new LogCopyAsked()));

        "Then nothing says it was copied"
            .x(() => this.user.LogCopy.ShouldBe(LogCopy.NotMade));
    }

    [Scenario]
    public void D_205_Clearing_the_log_deletes_every_line_before_it()
    {
        "Given the user tapped the item"
            .x(() => this.user.Tap("Paper"));

        "When the user clears the log"
            .x(() => this.user.Tell(new LogClearAsked()));

        "Then the tap is gone"
            .x(() => this.user.Log.ShouldNotContain("item-selected"));
    }

    [Scenario]
    public void Writing_works_without_the_log()
    {
        "Given an app without the log"
            .x(async () => this.user = await Writer.WithoutTheLog("Paper"));

        "And the title of the item is open"
            .x(() => this.user.Open("Paper"));

        "When the user changes it and presses Enter"
            .x(() => this.user.Type("Paper clip\n"));

        "Then the title is changed, and the next line is open"
            .x(() => this.user.Rows.ShouldBe("Paper clip\n|"));
    }

    [GeneratedRegex(@"^\d+\.\d{3} (user|app) [a-z]+ [a-z-]+( (events|origin|answer)=[a-z0-9]{1,8})*$")]
    private static partial Regex LineForm();
}
