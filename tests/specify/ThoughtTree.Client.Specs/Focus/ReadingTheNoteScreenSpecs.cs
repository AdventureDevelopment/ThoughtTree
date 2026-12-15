using LambdaTale;
using ThoughtTree.Client.Outline;
using ThoughtTree.Client.Specs.Support;

namespace ThoughtTree.Client.Specs.Focus;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-033")]
[Trait("ADR", "ADR-052")]
[Trait("ADR", "ADR-064")]
[Collection(SharedBrowser.Name)]
public sealed class ReadingTheNoteScreenSpecs(BrowserFixture browser)
{
    private const string EveryKindNote = "Plain **strong***emphasis*~~struck~~`code` [web](https://example.org) [item](item:ideas) ![a sketch](sketch.png)\nnext line\n\n- bullet\n\n1. number\n\n> quoted\n\n| a | b |\n| --- | --- |\n| c | d |\n\n---";

    private static readonly string[] EveryKindWords = ["Title", "Plain strongemphasisstruckcode web item", "sketch.png", "next line", "bullet", "number", "quoted", "a", "d"];

    private static readonly string[] EveryKindElements =
    [
        "h1",
        "p", "strong", "em", "s", "code", "a", "a", "span", "br",
        "ul", "li", "p",
        "ol", "li", "p",
        "blockquote", "p",
        "table", "thead", "tr", "th", "th", "tbody", "tr", "td", "td",
        "hr",
    ];

    private const string FormattedNote = "- Own words\n  - out loud\n- Later\n\n1. Read\n2. Write\n\nSee [the talk](https://example.org/talk) and **this**.";

    [Scenario]
    public void D_74_The_note_reads_with_real_headings_lists_and_links_for_screen_readers()
    {
        Phone phone = default!;

        "Given the app open on a phone with Focus on 'Ideas'"
            .x(async () =>
            {
                phone = await Phone.OpenAsync(browser);
                await phone.WriteAsync("Ideas");
                await phone.Focus.FocusOnAsync("Ideas");
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user types a heading, pastes a nested list, a numbered list and a link below it, and taps Done"
            .x(async () =>
            {
                await phone.TypeAsync("# What helps");
                await phone.PressAsync("Enter");
                await phone.PressAsync("Enter");
                await phone.PasteAsync(FormattedNote);
                await phone.TapControlAsync(OutlineTexts.Done);
            });

        "Then the note reads as a heading of level 1, a list of two items with a list inside, a numbered list of two items and a link"
            .x(async () => await phone.Focus.ShouldReadTheNoteAsAsync(
                "heading 1: What helps",
                "list of 2",
                "list of 1",
                "list of 2",
                "link: the talk"));

        "And the link opens a new browser tab without passing the page on"
            .x(async () => await phone.Focus.ShouldOpenTheLinkInANewTabAsync("the talk"));
    }

    [Scenario]
    public void D_74_Screen_readers_reach_the_read_note_by_swipe_and_by_touch_and_never_the_hidden_editor()
    {
        Phone phone = default!;

        "Given the app open on a phone with Focus on 'Ideas'"
            .x(async () =>
            {
                phone = await Phone.OpenAsync(browser);
                await phone.WriteAsync("Ideas");
                await phone.Focus.FocusOnAsync("Ideas");
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user writes a heading and a list with a link, and taps Done"
            .x(async () =>
            {
                await phone.TypeAsync("# What helps");
                await phone.PressAsync("Enter");
                await phone.PressAsync("Enter");
                await phone.PasteAsync("- See [the talk](https://example.org/talk)");
                await phone.TapControlAsync(OutlineTexts.Done);
            });

        "Then the note's accessibility tree holds the read heading, list and link and nothing of the editor"
            .x(async () => await phone.Focus.ShouldOfferScreenReadersOnlyTheReadNoteAsync("""
                - heading "What helps" [level=1]
                - list:
                  - listitem:
                    - paragraph:
                      - text: See
                      - link "the talk":
                        - /url: https://example.org/talk
                """));

        "And a touch on the heading finds the read heading, as touch exploration does"
            .x(async () => await phone.Focus.ShouldFindTheReadNoteUnderATouchOnAsync("What helps"));
    }

    [Scenario]
    public void D_74_A_link_to_another_item_opens_its_Focus_in_the_same_tab()
    {
        Phone phone = default!;

        "Given the app open on a phone with 'Ideas' and 'Draft', and Focus on 'Ideas' whose note links 'the draft' to 'Draft'"
            .x(async () =>
            {
                phone = await Phone.OpenAsync(browser);
                await phone.WriteAsync("Ideas", "Draft");
                var draft = await phone.Rows.KeyOfAsync("Draft");
                await phone.Focus.FocusOnAsync("Ideas");
                await phone.PasteAsync($"See [the draft](item:{draft})");
                await phone.TapControlAsync(OutlineTexts.Done);
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user taps 'the draft'"
            .x(async () => await phone.Focus.TapLinkAsync("the draft"));

        "Then Focus shows 'Draft'"
            .x(async () => await phone.Focus.ShouldShowFocusOnAsync("Draft"));

        "When the user goes back"
            .x(async () => await phone.GoBackInTheBrowserAsync());

        "Then Focus shows 'Ideas' again"
            .x(async () => await phone.Focus.ShouldShowFocusOnAsync("Ideas"));
    }

    [Scenario]
    public void D_74_A_tap_on_the_reading_note_starts_writing_where_the_user_tapped()
    {
        Phone phone = default!;

        "Given the app open on a tablet with a hardware keyboard with Focus on 'Ideas' whose note says 'First thoughts' and is read"
            .x(async () =>
            {
                phone = await Phone.OpenTabletWithAHardwareKeyboardAsync(browser);
                await phone.WriteAsync("Ideas");
                await phone.Focus.FocusOnAsync("Ideas");
                await phone.TypeAsync("First thoughts");
                await phone.TapControlAsync(OutlineTexts.Done);
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user taps the note at its start and types 'My '"
            .x(async () =>
            {
                await phone.Focus.TapTheReadNoteAtItsStartAsync();
                await phone.TypeAsync("My ");
            });

        "Then the note is written again with 'My ' in front"
            .x(async () => await phone.Focus.ShouldWriteTheNoteAsync("My First thoughts"));
    }

    [Scenario]
    public void D_61_While_writing_the_markers_show_only_on_the_line_with_the_cursor()
    {
        Phone phone = default!;

        "Given the app open on a phone with Focus on 'Ideas'"
            .x(async () =>
            {
                phone = await Phone.OpenAsync(browser);
                await phone.WriteAsync("Ideas");
                await phone.Focus.FocusOnAsync("Ideas");
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user types two lines with bold words, the cursor staying on the second"
            .x(async () =>
            {
                await phone.TypeAsync("Keep **this**");
                await phone.PressAsync("Enter");
                await phone.TypeAsync("and **that**");
            });

        "Then the first line shows 'Keep this' without markers and the second its markers faintly"
            .x(async () => await phone.Focus.ShouldShowTheWrittenLinesAsync("Keep this", "and **that**"));
    }

    [Scenario]
    public void The_editor_brings_no_styles_of_its_own_into_the_page_and_the_static_sheet_holds_all_it_needs()
    {
        Phone phone = default!;

        "Given the app open on a phone that records every violation of the content security policy"
            .x(async () =>
            {
                phone = await Phone.OpenAsync(browser);
                await phone.Focus.RecordPolicyViolationsAsync();
                await phone.WriteAsync("Ideas");
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user writes a formatted note with a table and a picture in Focus"
            .x(async () =>
            {
                await phone.Focus.FocusOnAsync("Ideas");
                await phone.PasteAsync("**bold** `code` ![chart](https://example.org/c.png)\n\n| a | b |\n| --- | --- |\n| 1 | 2 |");
            });

        "Then no policy violation occurred, the page holds no style element or adopted sheet, and the static sheet has every rule the editor asked for"
            .x(async () => await phone.Focus.ShouldHaveOnlyTheStaticStylesAsync());
    }

    [Scenario]
    public void D_61_D_74_Reading_and_writing_see_the_same_structure_in_every_sample_note()
    {
        Phone phone = default!;
        IReadOnlyList<string> disagreeing = [];

        "Given the app open on a phone with Focus on 'Ideas'"
            .x(async () =>
            {
                phone = await Phone.OpenAsync(browser);
                await phone.WriteAsync("Ideas");
                await phone.Focus.FocusOnAsync("Ideas");
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user writes each sample note in turn, replacing the one before"
            .x(async () => disagreeing = await phone.Focus.StructuresThatDisagreeAsync(async sample =>
            {
                await phone.PressAsync("ControlOrMeta+a");
                await phone.PasteAsync(sample);
            }));

        "Then the reading view and the editor find the same headings, lists, quotes, tables, formats, links and pictures in each"
            .x(() => disagreeing.ShouldBeEmpty());
    }

    [Scenario]
    public void D_196_Tab_from_the_title_reaches_the_note_and_starts_writing_it()
    {
        Phone phone = default!;

        "Given the app open on a tablet with a hardware keyboard with Focus on 'Ideas' whose note says 'First' and is read, with the keyboard on the title"
            .x(async () =>
            {
                phone = await Phone.OpenTabletWithAHardwareKeyboardAsync(browser);
                await phone.WriteAsync("Ideas");
                await phone.Focus.FocusOnAsync("Ideas");
                await phone.TypeAsync("First");
                await phone.PressAsync("Escape");
                await phone.Focus.TapFocusTitleAsync();
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user presses Tab and types ' thoughts'"
            .x(async () =>
            {
                await phone.PressAsync("Tab");
                await phone.TypeAsync(" thoughts");
            });

        "Then the note is written, shown to screen readers, with ' thoughts' at its end"
            .x(async () =>
            {
                await phone.Focus.ShouldWriteTheNoteAsync("First thoughts");
                await phone.Focus.ShouldShowTheEditorToScreenReadersAsync();
            });
    }

    [Scenario]
    public void D_74_A_screen_reader_activating_the_read_note_starts_writing_at_its_end()
    {
        Phone phone = default!;

        "Given the app open on a tablet with a hardware keyboard with Focus on 'Ideas' whose note says 'First' and is read"
            .x(async () =>
            {
                phone = await Phone.OpenTabletWithAHardwareKeyboardAsync(browser);
                await phone.WriteAsync("Ideas");
                await phone.Focus.FocusOnAsync("Ideas");
                await phone.TypeAsync("First");
                await phone.TapControlAsync(OutlineTexts.Done);
            })
            .Teardown(async () => await phone.CloseAsync());

        "When a screen reader activates the read note and the user types ' thoughts'"
            .x(async () =>
            {
                await phone.Focus.ActivateTheReadNoteAsAScreenReaderAsync();
                await phone.TypeAsync(" thoughts");
            });

        "Then the note is written with ' thoughts' at its end"
            .x(async () => await phone.Focus.ShouldWriteTheNoteAsync("First thoughts"));
    }

    [Scenario]
    public void D_74_The_reading_view_shows_every_kind_of_block_and_text_format()
    {
        Phone phone = default!;

        "Given the app open on a phone with Focus on 'Ideas'"
            .x(async () =>
            {
                phone = await Phone.OpenAsync(browser);
                await phone.WriteAsync("Ideas");
                await phone.Focus.FocusOnAsync("Ideas");
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user types a heading, pastes every other kind of block and text format below it, and taps Done"
            .x(async () =>
            {
                await phone.TypeAsync("# Title");
                await phone.PressAsync("Enter");
                await phone.PressAsync("Enter");
                await phone.PasteAsync(EveryKindNote);
                await phone.TapControlAsync(OutlineTexts.Done);
            });

        "Then the reading view shows a heading, a paragraph with every format and a line break, both lists, a quote, a table and a divider"
            .x(async () => await phone.Focus.ShouldReadTheNoteElementsAsync(EveryKindElements));

        "And it shows the words of each"
            .x(async () => await phone.Focus.ShouldReadTheNoteWordsAsync(EveryKindWords));
    }
}
