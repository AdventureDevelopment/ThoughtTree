using LambdaTale;
using ThoughtTree.Client.App.Export.Formats;
using ThoughtTree.Client.App.Specs.Support;

namespace ThoughtTree.Client.App.Specs.Export;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-019")]
[Trait("ADR", "ADR-052")]
public sealed class ReadingOpmlFromElsewhereSpecs
{
    [Scenario]
    public void D_204_Outlines_become_items_and_other_details_are_named_with_how_many_items_had_them()
    {
        ReadDocument read = default!;

        "When an OPML file of another outliner is read, with dates, colours and a comment element"
            .x(() => read = ReadFile.Of("""
                <?xml version="1.0"?>
                <opml version="2.0"><head><title>Plans</title></head><body>
                <outline text="Trip" created="2020" _note="Pack light&#10;and early"><outline text="Train" created="2021" color="red"/></outline>
                <outline title="Books"><comment>later</comment><outline text="Novel"><comment>x</comment></outline><comment>again</comment></outline>
                </body></opml>
                """));

        "Then each outline is an item with its text, or its title where it has no text, and its note"
            .x(() => ReadFile.Items(read).ShouldBe("0 Trip: Pack light\nand early\n1 Train: \n0 Books: \n1 Novel: "));

        "And the rest is left out, by kind"
            .x(() => ReadFile.LeftOut(read).ShouldBe("created 2, color 1, comment 2"));
    }

    [Scenario]
    public void An_outline_in_a_wrong_place_never_breaks_the_nesting()
    {
        ReadDocument read = default!;

        "When an OPML file is read with outlines above the body, right under the root and inside another element"
            .x(() => read = ReadFile.Of("""<opml><outline text="Root"/><head><outline text="Head"/></head><body><group><outline text="Grouped"><outline text="Inside"/></outline></group></body></opml>"""));

        "Then only the outlines of the body are items, nested as outlines"
            .x(() => ReadFile.Items(read).ShouldBe("0 Grouped: \n1 Inside: "));
    }

    [Scenario]
    public void A_document_type_is_skipped_and_nothing_it_names_is_read()
    {
        ReadDocument read = default!;

        "When an OPML file is read whose document type names an outside file and defines entities that nest"
            .x(() => read = ReadFile.Of("""<!DOCTYPE opml SYSTEM "file:///etc/passwd" [<!ENTITY a "aaaa"><!ENTITY b "&a;&a;&a;&a;">]><opml><body><outline text="Kept"/></body></opml>"""));

        "Then the file comes in without it"
            .x(() => ReadFile.Items(read).ShouldBe("0 Kept: "));
    }

    [Scenario]
    public void D_204_A_file_nested_very_deep_is_read_without_going_down_itself()
    {
        ReadDocument read = default!;

        "When an OPML file is read that nests 49,000 outlines"
            .x(() => read = ReadFile.Of("<opml><body>" + string.Concat(Enumerable.Repeat("<outline text=\"a\">", 49_000)) + string.Concat(Enumerable.Repeat("</outline>", 49_000)) + "</body></opml>"));

        "Then the last one is 48,999 levels down"
            .x(() => read.ShouldBeOfType<ReadDocument.Outline>().Items[^1].Depth.ShouldBe(48_999));
    }

    [Scenario]
    public void D_204_More_items_than_the_device_can_take_are_told_before_all_are_read()
    {
        ReadDocument read = default!;

        "When an OPML file is read with one outline more than the bound"
            .x(() => read = ReadFile.Of("<opml><body>" + string.Concat(Enumerable.Repeat("<outline text=\"a\"/>", DocumentBounds.MostItems + 1)) + "</body></opml>"));

        "Then it has too many items"
            .x(() => read.ShouldBe(new ReadDocument.BeyondDevice(DocumentBound.Items)));
    }
}
