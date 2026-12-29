using LambdaTale;
using ThoughtTree.Client.Specs.Support;

namespace ThoughtTree.Client.Specs.Outline;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-032")]
[Trait("ADR", "ADR-101")]
public sealed class WritingTheTutorialSpecs
{
    public static TheoryData<string> Languages => [.. TutorialOnTheDevice.Languages];

    [Scenario]
    [MemberData(nameof(Languages))]
    public void D_69_The_tutorial_s_tree_written_as_a_document_is_its_text_so_no_line_is_lost(string language)
    {
        TutorialOnTheDevice device = default!;
        var written = "";

        $"Given the tutorial in the language '{language}'"
            .x(() => device = TutorialOnTheDevice.StartedIn(language));

        "When its tree is written as a document"
            .x(() => written = device.AsADocument());

        "Then it is the tutorial's text, blank lines around every title and note included"
            .x(() => written.ShouldBe(TutorialOnTheDevice.TextIn(language)));
    }
}
