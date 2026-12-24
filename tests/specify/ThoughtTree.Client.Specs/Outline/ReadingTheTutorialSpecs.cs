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
    public void D_69_The_tutorial_exists_in_English_and_German()
    {
        IReadOnlyList<string> languages = [];

        "When the languages of the tutorial are looked up"
            .x(() => languages = TutorialOnTheDevice.Languages);

        "Then they are English and German"
            .x(() => languages.ShouldBe(["de", "en"], ignoreOrder: true));
    }
}
