using LambdaTale;
using ThoughtTree.Client.Adapters;
using ThoughtTree.Client.App.Diagnostics;

namespace ThoughtTree.Client.Specs.Diagnostics;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-042")]
[Trait("ADR", "ADR-051")]
[Trait("ADR", "ADR-064")]
public sealed class NamingCausesSpecs
{
    [Scenario]
    [InlineData("click|touch|1|more|3|0|false", "Tap on more in row 3")]
    [InlineData("click|mouse|1|more|3|0|false", "Click on more in row 3")]
    [InlineData("click||0|more|3|0|false", "Key on more in row 3")]
    [InlineData("pointerdown|touch|0|node|2|0|false", "Tap on node in row 2")]
    [InlineData("pointerdown|mouse|0|node|2|0|false", "Click on node in row 2")]
    [InlineData("dragreport|||node|2|0|false", "Drag on node in row 2")]
    [InlineData("keydown||0|node||150.4|false", "Key on node in no row")]
    [InlineData("paste||0|focus-title||0|false", "Paste on focus-title in no row")]
    [InlineData("click|touch|1|my secret||0|false", "Tap on unknown in no row")]
    public void D_205_What_the_browser_reports_becomes_the_cause_in_fixed_words(string facts, string described)
    {
        UserInput? cause = null;

        "When a command asks for its cause"
            .x(() => cause = BrowserInput.Of(facts));

        "Then it says how it was done, on which part and in which row"
            .x(() => $"{cause!.Kind} on {cause.Part} in {(cause.Row is { } row ? $"row {row.Value}" : "no row")}".ShouldBe(described));
    }

    [Scenario]
    [InlineData("keydown||0|node||150.5|false", KeyRepeat.First)]
    [InlineData("keydown||0|node||150.5|true", KeyRepeat.Held)]
    public void D_205_A_key_says_how_long_it_waited_and_whether_it_is_held(string facts, KeyRepeat expected)
    {
        UserInput? cause = null;

        "When a command asks for its cause"
            .x(() => cause = BrowserInput.Of(facts));

        "Then it has both"
            .x(() => (cause!.Waited, cause.Repeat).ShouldBe((TimeSpan.FromMilliseconds(150.5), expected)));
    }

    [Scenario]
    public void D_205_Without_a_report_there_is_no_cause()
    {
        UserInput? cause = new(InputKind.Tap, LogWord.Unknown, null, TimeSpan.Zero, KeyRepeat.First);

        "When a command asks while the browser handles nothing"
            .x(() => cause = BrowserInput.Of(null));

        "Then there is none"
            .x(() => cause.ShouldBeNull());
    }
}
