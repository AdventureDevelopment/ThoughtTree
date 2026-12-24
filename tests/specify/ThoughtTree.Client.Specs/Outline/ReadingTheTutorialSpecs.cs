using LambdaTale;
using ThoughtTree.Client.Specs.Support;

namespace ThoughtTree.Client.Specs.Outline;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-032")]
public sealed class ReadingTheTutorialSpecs
{
    public static TheoryData<string> Languages => [.. TutorialOnTheDevice.Languages];

    [Scenario]
    [MemberData(nameof(Languages))]
    public void D_69_D_197_The_tutorial_s_titles_notes_depths_and_order_are_fixed_in_every_language(string language)
    {
        TutorialOnTheDevice device = default!;

        $"When the app starts for the first time in the language '{language}'"
            .x(() => device = TutorialOnTheDevice.StartedIn(language));

        "Then the tree is the one fixed for this language"
            .x(() => device.Tree().ShouldBe(TutorialOnTheDevice.FixedTreeIn(language)));
    }

    [Scenario]
    [Trait("ADR", "ADR-101")]
    [MemberData(nameof(Languages))]
    public void D_69_The_tutorial_s_text_is_the_document_the_app_writes_for_its_tree_so_no_line_is_lost(string language)
    {
        TutorialOnTheDevice device = default!;
        var written = "";

        $"Given the tutorial in the language '{language}'"
            .x(() => device = TutorialOnTheDevice.StartedIn(language));

        "When the user exports it as Markdown"
            .x(async () => written = await device.ExportAsync());

        "Then the file is the tutorial's text, blank lines around every title and note included"
            .x(() => written.ShouldBe(TutorialOnTheDevice.TextIn(language)));
    }

    [Scenario]
    public void D_69_The_tutorial_exists_in_English_and_German()
    {
        IReadOnlyList<string> languages = [];

        "When the languages of the tutorial are looked up"
            .x(() => languages = TutorialOnTheDevice.Languages);

        "Then they are English and German"
            .x(() => languages.ShouldBe(["de", "en"], ignoreOrder: true));
    }
}
