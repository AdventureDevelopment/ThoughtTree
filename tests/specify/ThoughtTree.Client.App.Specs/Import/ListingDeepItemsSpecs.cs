using LambdaTale;
using ThoughtTree.Client.App.Specs.Support;
using ThoughtTree.Testing.Outline;

namespace ThoughtTree.Client.App.Specs.Import;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-052")]
[Trait("ADR", "ADR-072")]
public sealed class ListingDeepItemsSpecs
{
    private const int LevelsBelowTheTarget = 99;

    [Scenario]
    public void D_204_Items_below_level_100_become_a_nested_list_in_the_note_of_the_last_that_fits()
    {
        var device = new Device();

        "Given 'Ideas'"
            .x(() => device.Write("Ideas"));

        "When the user imports a chain of 102 steps, the 99th and the 101st with a note, and expands all"
            .x(async () => await device.ImportFileAndExpandAllAsync("Ideas", "steps.opml", Chain(102, new() { [99] = "Its own note", [101] = "Ask first\n\n\nthen go" })));

        "Then the outline ends with the 99th, on level 100, and the report"
            .x(() => (device.Outline.Split('\n').Length, device.Outline.Contains("- Step 100", StringComparison.Ordinal), device.Outline.EndsWith("    - Report", StringComparison.Ordinal)).ShouldBe((101, false, true)));

        "And its note holds its own text, a line, and the deeper steps as a list with their notes under them"
            .x(() => device.StoredNoteOf("Step 99").ShouldBe("Its own note\n\nDeeper:\n\n- Step 100\n  - Step 101\n\n    Ask first\n\n    then go\n    - Step 102"));

        "And it reads as a nested list"
            .x(() => device.FormattedNoteOf("Step 99").ShouldBe("<p>Its own note</p><p>Deeper:</p><ul><li><p>Step 100</p><ul><li><p>Step 101</p><p>Ask first</p><p>then go</p><ul><li><p>Step 102</p></li></ul></li></ul></li></ul>"));
    }

    [Scenario]
    public void D_204_The_message_counts_only_what_became_an_item()
    {
        var device = new Device();

        "Given 'Ideas'"
            .x(() => device.Write("Ideas"));

        "When the user imports a chain of 152 steps"
            .x(async () => await device.ImportFileAsync("Ideas", "steps.opml", Chain(152)));

        "Then the message counts 99 items"
            .x(() => device.ImportMessage.Imported.Value.ShouldBe(99));
    }

    [Scenario]
    public void D_204_The_report_says_that_listed_items_are_no_items_any_more()
    {
        var device = new Device();

        "Given a chain of 152 steps imported into 'Ideas'"
            .x(async () => await device.Write("Ideas").ImportFileAsync("Ideas", "steps.opml", Chain(152)));

        "When the user expands all"
            .x(() => device.ExpandAll());

        "Then the report names the item and how many it lists"
            .x(() => device.StoredNoteOf("Report").ShouldBe("From steps.opml\n\nListed, 53 in all:\n\n- Step 99: 53"));
    }

    [Scenario]
    [InlineData("-", "\\-")]
    [InlineData("--", "\\--")]
    [InlineData("- a", "\\- a")]
    [InlineData("1. a", "1\\. a")]
    [InlineData("# a", "\\# a")]
    [InlineData("&gt; a", "\\> a")]
    [InlineData("```", "\\```")]
    [InlineData("**a**", "\\**a**")]
    [InlineData("2020 was good", "2020 was good")]
    public void A_listed_title_that_looks_like_structure_stays_a_title(string title, string written)
    {
        var device = new Device();

        "Given 'Ideas'"
            .x(() => device.Write("Ideas"));

        $"When the user imports a chain whose 100th title is '{title}', and expands all"
            .x(async () => await device.ImportFileAndExpandAllAsync("Ideas", "steps.opml", Chain(101).Replace("Step 100", title, StringComparison.Ordinal)));

        "Then the list line is escaped where it needs to be"
            .x(() => device.StoredNoteOf("Step 99").ShouldBe($"Deeper:\n\n- {written}\n  - Step 101"));
    }

    [Scenario]
    public void D_204_A_list_too_long_or_too_deep_for_one_note_goes_on_in_an_item_right_after()
    {
        var device = new Device();
        var second = "";

        "Given 'Ideas'"
            .x(() => device.Write("Ideas"));

        "When the user imports a chain of 210 steps, and expands all"
            .x(async () =>
            {
                await device.ImportFileAndExpandAllAsync("Ideas", "steps.opml", Chain(210));
                second = device.StoredNoteOf("Step 99 (2)");
            });

        "Then the second part stands on the same level and says where it goes on"
            .x(() => second.ShouldStartWith("Inside Step 199:\n\n- Step 200\n  - Step 201\n"));

        "And the first part holds the 100 levels a note can show"
            .x(() => device.StoredNoteOf("Step 99").ShouldEndWith("- Step 199"));
    }

    [Scenario]
    public void D_204_On_the_last_level_the_rest_of_a_long_title_and_the_report_stand_right_after()
    {
        var device = new Device();
        var title = new string('t', 999);

        "Given a chain of 98 steps in 'Ideas', all expanded, so that one level is left below the last"
            .x(async () => await device.Write("Ideas").ImportFileAndExpandAllAsync("Ideas", "steps.opml", Chain(98)));

        "When the user imports an item with a title that is too long, and an item inside it, into the last step, and expands all"
            .x(async () => await device.ImportFileAndExpandAllAsync("Step 98", "a.opml", OpmlText.Of(OpmlText.Outline($"{title} rest", inside: OpmlText.Outline("Inside")))));

        "Then the rest of the title and the report are its siblings"
            .x(() => device.Outline.Split('\n')[^3..].Select(line => line.Trim()).ShouldBe([$"- {title}", "- rest", "- Report"]));

        "And the item inside is a list line of its note"
            .x(() => device.StoredNoteOf(title).ShouldBe("Deeper:\n\n- Inside"));
    }

    [Scenario]
    public void D_204_The_sheet_for_an_item_on_the_last_level_names_the_one_on_level_90()
    {
        var device = new Device();

        "Given a chain of 99 steps in 'Ideas', all expanded"
            .x(async () => await device.Write("Ideas").ImportFileAndExpandAllAsync("Ideas", "steps.opml", Chain(LevelsBelowTheTarget)));

        "When the user chooses a file for the last step"
            .x(async () => await device.ChooseFileAsync("Step 99", "new.opml", OpmlText.Of(OpmlText.Outline("New"))));

        "Then the sheet names the step on level 90"
            .x(() => device.ImportSheet.ShouldBe("new.opml into Step 99: 1 items, 0 with a note, 1 imported, last in Step 89 above"));
    }

    [Scenario]
    public void D_204_An_item_on_the_last_level_passes_the_copy_on_to_the_one_on_level_90()
    {
        var device = new Device();

        "Given a chain of 99 steps in 'Ideas', all expanded, and the sheet of a file for the last step"
            .x(async () =>
            {
                await device.Write("Ideas").ImportFileAndExpandAllAsync("Ideas", "steps.opml", Chain(LevelsBelowTheTarget));
                await device.ChooseFileAsync("Step 99", "new.opml", OpmlText.Of(OpmlText.Outline("New")));
            });

        "When the user imports it"
            .x(async () => await device.ImportAsync());

        "Then the copy stands last inside the step on level 90"
            .x(() => device.Outline.ShouldEndWith($"\n{new string(' ', 2 * 90)}- New"));

        "And the step the file was chosen for stays selected"
            .x(() => device.Selected.ShouldBe("Step 99"));
    }

    private static string Chain(int steps, Dictionary<int, string>? notes = null) => OpmlText.Chain("Step", steps, notes);
}
