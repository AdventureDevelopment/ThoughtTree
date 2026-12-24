using LambdaTale;
using ThoughtTree.Client.App.Export.Formats;
using ThoughtTree.Client.App.Specs.Support;

namespace ThoughtTree.Client.App.Specs.Export;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-019")]
[Trait("ADR", "ADR-072")]
public sealed class ReadingMarkdownFromElsewhereSpecs
{
    [Scenario]
    public void D_204_The_text_and_its_headings_are_read_side_by_side()
    {
        ReadDocument.Text read = default!;

        "When a Markdown file of another app is read, with text before its first heading and a comment sign in a code block"
            .x(() => read = (ReadDocument.Text)ReadFile.Of("Intro\n\n## Plan ##\n\n- one\n\n```sh\n# no heading\n```\n\n###### Detail\n"));

        "Then the original text is kept"
            .x(() => read.Content.ShouldBe("Intro\n\n## Plan ##\n\n- one\n\n```sh\n# no heading\n```\n\n###### Detail\n"));

        "And its headings are read with their levels and the text under them, the code block as text"
            .x(() => Shown(read).ShouldBe("Intro|2 Plan: - one\n\n```sh\n# no heading\n```|6 Detail: "));
    }

    [Scenario]
    public void D_204_The_properties_at_the_top_are_left_out_and_named()
    {
        ReadDocument.Text read = default!;

        "When a Markdown file is read that starts with properties"
            .x(() => read = (ReadDocument.Text)ReadFile.Of("---\ntags:\n  - product\naliases: [x]\n# a comment\n---\n# Ideas\n"));

        "Then the text starts after them"
            .x(() => read.Content.ShouldBe("# Ideas\n"));

        "And they are named"
            .x(() => ReadFile.LeftOut(read).ShouldBe("tags 1, aliases 1"));
    }

    [Scenario]
    public void Text_between_two_dividers_at_the_top_is_text_and_no_property()
    {
        ReadDocument.Text read = default!;

        "When a Markdown file is read that starts with a divider, a sentence and another divider"
            .x(() => read = (ReadDocument.Text)ReadFile.Of("---\nWrite: often, and by hand\nThen rest\n---\nMore\n"));

        "Then nothing of it is left out"
            .x(() => (read.Content, ReadFile.LeftOut(read)).ShouldBe(("---\nWrite: often, and by hand\nThen rest\n---\nMore\n", "")));
    }

    [Scenario]
    public void D_204_What_another_app_added_to_ThoughtTrees_own_file_is_kept_or_named()
    {
        ReadDocument.Outline read = default!;

        "When ThoughtTree's own Markdown file is read with a property and a sentence another app put in"
            .x(() => read = (ReadDocument.Outline)ReadFile.Of("---\ntags: [a]\nthoughttree-document: 1\n---\nAdded above\n\n# Ideas\n"));

        "Then the sentence is the text before the first item"
            .x(() => read.Lead.ShouldBe("Added above"));

        "And the property is left out"
            .x(() => ReadFile.LeftOut(read).ShouldBe("tags 1"));
    }

    private static string Shown(ReadDocument.Text text) =>
        string.Join('|', text.Headings.Sections.Select(section => $"{section.Level} {section.Title}: {section.Text}").Prepend(text.Headings.Lead));
}
