using LambdaTale;
using ThoughtTree.Client.App.Import;
using ThoughtTree.Client.App.Specs.Support;

namespace ThoughtTree.Client.App.Specs.Import;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-041")]
[Trait("ADR", "ADR-080")]
public sealed class ShowingTheImportSheetSpecs
{
    private const string OwnFile = "---\nthoughttree-document: 1\n---\n\n# The product\n\nA note\n\n## Export\n\n### Markdown\n\n## Sync\n";

    [Scenario]
    public void D_204_The_sheet_names_the_file_its_items_and_the_place()
    {
        var device = new Device();

        "Given 'Ideas' with 'Draft' inside"
            .x(() => device.Write("Ideas", "  Draft"));

        "When the user chooses a file of ThoughtTree with four items for 'Ideas'"
            .x(async () => await device.ChooseFileAsync("Ideas", "product.md", OwnFile));

        "Then the sheet names the file, the items, those with a note, and the place"
            .x(() => device.ImportSheet.ShouldBe("product.md into Ideas: 4 items, 1 with a note, 4 imported, first in Ideas"));

        "And it names the first items in it"
            .x(() => (device.ImportOffer.Plan.First.Text, string.Join(", ", device.ImportOffer.Plan.FirstInside.Select(title => title.Text))).ShouldBe(("The product", "Export, Sync")));

        "And nothing is added"
            .x(() => device.Outline.ShouldBe("- Ideas\n  - Draft"));
    }

    [Scenario]
    public void D_204_A_collapsed_item_gets_the_copy_last()
    {
        var device = new Device();

        "Given 'Ideas' collapsed, with 'Draft' inside"
            .x(() => device.Write("Ideas", "  Draft").TapArrowOf("Ideas"));

        "When the user chooses a file for it"
            .x(async () => await device.ChooseFileAsync("Ideas", "product.md", OwnFile));

        "Then the sheet says that the copy goes last inside it"
            .x(() => device.ImportSheet.ShouldEndWith("last in collapsed Ideas"));
    }

    [Scenario]
    public void D_204_D_155_A_file_with_headings_from_another_app_asks_what_they_become()
    {
        var device = new Device();

        "Given 'Ideas'"
            .x(() => device.Write("Ideas"));

        "When the user chooses a Markdown file of another app with two headings at the top"
            .x(async () => await device.ChooseFileAsync("Ideas", "notes.md", "# One\n\ntext\n\n# Two\n"));

        "Then the sheet asks, turning them into items is chosen, and the counts of both answers include the item named after the file"
            .x(() => device.ImportSheet.ShouldBe("notes.md into Ideas: 2 headings, TurnIntoItems (3 or 1); 3 items, 1 with a note, 3 imported, first in Ideas"));
    }

    [Scenario]
    public void D_204_A_joined_emoji_in_the_file_name_stays_whole_in_the_title()
    {
        var device = new Device();

        "Given 'Ideas'"
            .x(() => device.Write("Ideas"));

        "When the user chooses a file with two top items, named with a family emoji and an invisible character"
            .x(async () => await device.ChooseFileAsync("Ideas", "Our \U0001F468\u200D\U0001F469\u200D\U0001F467\u200E trip.opml", "<opml><body><outline text=\"A\"/><outline text=\"B\"/></body></opml>"));

        "Then the item named after the file keeps the emoji and drops the invisible character"
            .x(() => device.ImportOffer.Plan.First.Text.ShouldBe("Our \U0001F468\u200D\U0001F469\u200D\U0001F467 trip"));
    }

    [Scenario]
    public void D_204_The_other_answer_about_headings_changes_the_counts()
    {
        var device = new Device();

        "Given the question about the headings of a file"
            .x(async () => await device.Write("Ideas").ChooseFileAsync("Ideas", "notes.md", "# One\n\n# Two\n"));

        "When the user chooses to keep one note"
            .x(() => device.ChooseHeadings(HeadingChoice.KeepAsOneNote));

        "Then one item with a note is imported"
            .x(() => device.ImportSheet.ShouldBe("notes.md into Ideas: 2 headings, KeepAsOneNote (3 or 1); 1 items, 1 with a note, 1 imported, first in Ideas"));
    }

    [Scenario]
    [InlineData("scan.pdf", "%PDF\0", "NeitherFormat")]
    [InlineData("empty.md", "\n", "Empty")]
    [InlineData("cut.opml", "<opml><bo", "NothingReadable")]
    [InlineData("new.md", "---\nthoughttree-document: 2\n---\n# A\n", "NewerVersion")]
    public void D_204_A_file_that_cannot_come_in_is_refused_with_its_reason(string name, string content, string reason)
    {
        var device = new Device();

        "Given 'Ideas'"
            .x(() => device.Write("Ideas"));

        $"When the user chooses '{name}'"
            .x(async () => await device.ChooseFileAsync("Ideas", name, content));

        "Then the sheet gives the reason"
            .x(() => device.ImportSheet.ShouldBe($"{name} into Ideas: {reason}"));

        "And nothing can be imported"
            .x(() => device.OpenImportSheet.MayImport().ShouldBeFalse());
    }

    [Scenario]
    [InlineData(500, false)]
    [InlineData(501, true)]
    public void D_204_The_sheet_says_that_a_file_with_more_than_500_items_is_large(int items, bool large)
    {
        var device = new Device();
        var inside = string.Concat(Enumerable.Repeat("<outline text=\"Item\"/>", items - 1));

        "Given 'Ideas'"
            .x(() => device.Write("Ideas"));

        $"When the user chooses a file with {items} items"
            .x(async () => await device.ChooseFileAsync("Ideas", "many.opml", $"<opml><body><outline text=\"Many\">{inside}</outline></body></opml>"));

        "Then the sheet tells a large file from a small one"
            .x(() => device.ImportOffer.IsLarge().ShouldBe(large));
    }

    [Scenario]
    public void D_204_A_file_too_large_or_kept_back_by_the_device_is_told()
    {
        var device = new Device();
        IReadOnlyList<string?> sheets = [];

        "Given 'Ideas'"
            .x(() => device.Write("Ideas"));

        "When the user chooses a file of 340 MB, and then one the device does not hand over"
            .x(async () =>
            {
                await device.ChooseAsync("Ideas", ChosenFile.TooLarge(new ChosenFileName("all.opml"), new ByteCount(340L * 1024 * 1024)));
                var tooLarge = device.ImportSheet;
                await device.ChooseAsync("Ideas", ChosenFile.NotHandedOver(new ChosenFileName("cloud.opml")));
                sheets = [tooLarge, device.ImportSheet];
            });

        "Then the sheet says each"
            .x(() => sheets.ShouldBe(["all.opml into Ideas: TooLarge 340 MB", "cloud.opml into Ideas: NotHandedOver"]));
    }

    [Scenario]
    public void D_204_A_file_over_the_bound_is_told_with_its_size_when_its_content_was_handed_over()
    {
        var device = new Device();

        "Given 'Ideas'"
            .x(() => device.Write("Ideas"));

        "When the user chooses a file one byte over 20 MB"
            .x(async () => await device.ChooseFileAsync("Ideas", "all.md", new byte[(20 * 1024 * 1024) + 1]));

        "Then the sheet says how large it is"
            .x(() => device.ImportSheet.ShouldBe("all.md into Ideas: TooLarge 21 MB"));
    }

    [Scenario]
    public void D_204_More_items_after_dividing_than_the_device_can_take_are_refused()
    {
        var device = new Device();

        "Given 'Ideas'"
            .x(() => device.Write("Ideas"));

        "When the user chooses a file whose one title divides into more parts than the bound"
            .x(async () => await device.ChooseFileAsync("Ideas", "long.opml", $"<opml><body><outline text=\"{new string('a', 16_000_000)}\"/>{string.Concat(Enumerable.Repeat("<outline text=\"a\"/>", 34_000))}</body></opml>"));

        "Then it has too many items"
            .x(() => device.ImportSheet.ShouldBe("long.opml into Ideas: TooManyItems"));
    }

    [Scenario]
    [InlineData(50_000, "", "50000 items, 0 with a note, 50000 imported, first in Ideas")]
    [InlineData(50_000, " created=\"1\"", "TooManyItems")]
    [InlineData(49_999, " created=\"1\"", "49999 items, 0 with a note, 49999 imported, first in Ideas")]
    public void D_204_The_bound_counts_the_report_as_well(int items, string detail, string shown)
    {
        var device = new Device();

        "Given 'Ideas'"
            .x(() => device.Write("Ideas"));

        $"When the user chooses a file with {items} items under one top item{(detail.Length > 0 ? ", one with a detail left out" : "")}"
            .x(async () => await device.ChooseFileAsync("Ideas", "many.opml", $"<opml><body><outline text=\"Top\"{detail}>{string.Concat(Enumerable.Repeat("<outline text=\"a\"/>", items - 1))}</outline></body></opml>"));

        "Then it is offered up to the bound, and refused above it"
            .x(() => device.ImportSheet.ShouldBe($"many.opml into Ideas: {shown}"));
    }
}
