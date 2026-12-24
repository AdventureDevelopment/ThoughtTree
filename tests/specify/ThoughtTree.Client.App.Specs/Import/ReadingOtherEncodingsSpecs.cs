using LambdaTale;
using ThoughtTree.Client.App.Import;
using ThoughtTree.Client.App.Specs.Support;

namespace ThoughtTree.Client.App.Specs.Import;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-042")]
public sealed class ReadingOtherEncodingsSpecs
{
    private const string Umlauts = "# Gr\u00FC\u00DFe aus Z\u00FCrich\n\nIm Caf\u00E9: \u201Eso\u201C\n";

    [Scenario]
    public void D_204_An_encoding_the_file_names_is_converted_and_told()
    {
        var device = new Device();

        "Given 'Ideas'"
            .x(() => device.Write("Ideas"));

        "When the user chooses an OPML file that names windows-1252"
            .x(async () => await device.ChooseFileAsync("Ideas", "old.opml", Device.InWindows1252("<?xml version=\"1.0\" encoding=\"windows-1252\"?><opml><body><outline text=\"Gr\u00FC\u00DFe\"/></body></opml>")));

        "Then the title reads right"
            .x(() => device.ImportOffer.Plan.First.Text.ShouldBe("Gr\u00FC\u00DFe"));

        "And the sheet names the encoding"
            .x(() => EncodingOf(device).ShouldBe("named windows-1252"));
    }

    [Scenario]
    public void D_204_An_encoding_the_file_does_not_name_is_proposed_with_words_that_depend_on_it()
    {
        var device = new Device();

        "Given 'Ideas'"
            .x(() => device.Write("Ideas"));

        "When the user chooses a Markdown file in windows-1252"
            .x(async () => await device.ChooseFileAsync("Ideas", "old.md", Device.InWindows1252(Umlauts)));

        "Then the sheet proposes Western European and shows the words with other letters"
            .x(() => EncodingOf(device).ShouldBe("guessed WesternEuropean, Folded: Gr\u00FC\u00DFe \u00B7 Z\u00FCrich \u00B7 Caf\u00E9: \u00B7 \u201Eso\u201C"));
    }

    [Scenario]
    [InlineData("<?xml version=\"1.0\" encoding=\"UTF-8\"?><opml><body><outline text=\"Gr\u00FC\u00DFe\"/></body></opml>")]
    [InlineData("<?xml version=\"1.0\" encoding=\"x-unknown\"?><opml><body><outline text=\"Gr\u00FC\u00DFe\"/></body></opml>")]
    public void D_204_A_name_that_does_not_fit_or_is_unknown_counts_as_none(string file)
    {
        var device = new Device();

        "Given 'Ideas'"
            .x(() => device.Write("Ideas"));

        "When the user chooses an OPML file in windows-1252 that names another encoding"
            .x(async () => await device.ChooseFileAsync("Ideas", "old.opml", Device.InWindows1252(file)));

        "Then the sheet proposes one"
            .x(() => EncodingOf(device).ShouldStartWith("guessed WesternEuropean"));
    }

    [Scenario]
    public void D_204_Another_choice_reads_the_file_again()
    {
        var device = new Device();
        IReadOnlyList<string> words = [];

        "Given the sheet of a Cyrillic file, read as Western European, with the choices unfolded"
            .x(async () =>
            {
                await device.Write("Ideas").ChooseFileAsync("Ideas", "old.md", [0x23, 0x20, 0xCF, 0xF0, 0xE8, 0xE2, 0xE5, 0xF2]);
                device.UnfoldEncodings();
            });

        "When the user chooses Cyrillic"
            .x(async () =>
            {
                words = device.ImportOffer.Encoding.Match(() => [], _ => [], guess => guess.Choices.Take(3).Select(choice => choice.Words.Text).ToList());
                await device.ReadAgainAsync(TextEncoding.Cyrillic);
            });

        "Then each choice had shown the words as it reads them"
            .x(() => words.ShouldBe(["\u00CF\u00F0\u00E8\u00E2\u00E5\u00F2", "\u010E\u0111\u010D\u00E2\u013A\u0148", "\u041F\u0440\u0438\u0432\u0435\u0442"]));

        "And the sheet now offers the title in Cyrillic, with the choices still unfolded"
            .x(() => (device.ImportOffer.Plan.First.Text, EncodingOf(device)).ShouldBe(("\u041F\u0440\u0438\u0432\u0435\u0442", "guessed Cyrillic, Unfolded: \u041F\u0440\u0438\u0432\u0435\u0442")));
    }

    [Scenario]
    public void D_204_The_answer_about_headings_stays_when_the_file_is_read_again()
    {
        var device = new Device();

        "Given the question about the headings of a file in windows-1252, answered with one note"
            .x(async () =>
            {
                await device.Write("Ideas").ChooseFileAsync("Ideas", "old.md", Device.InWindows1252(Umlauts));
                device.ChooseHeadings(HeadingChoice.KeepAsOneNote);
            });

        "When the user chooses another encoding"
            .x(async () => await device.ReadAgainAsync(TextEncoding.CentralEuropean));

        "Then the sheet still offers one note"
            .x(() => device.ImportSheet.ShouldBe("old.md into Ideas: 1 headings, KeepAsOneNote (1 or 1); 1 items, 1 with a note, 1 imported, first in Ideas"));
    }

    [Scenario]
    public void D_204_Nothing_can_be_imported_while_the_file_is_read_again()
    {
        var device = new Device();
        var mayImport = true;

        "Given the sheet of a long file in windows-1252"
            .x(async () => await device.Write("Ideas").ChooseFileAsync("Ideas", "old.md", Device.InWindows1252(string.Concat(Enumerable.Repeat(Umlauts, 60)))));

        "When the user chooses another encoding on a slow device"
            .x(async () =>
            {
                device.StartReadingAgainSlowly(TextEncoding.Turkish);
                mayImport = device.OpenImportSheet.MayImport();
                await device.FinishItAsync();
            });

        "Then Import waits until the file is read"
            .x(() => (mayImport, device.OpenImportSheet.MayImport()).ShouldBe((false, true)));
    }

    [Scenario]
    public void D_204_Closing_the_sheet_ends_reading_again()
    {
        var device = new Device();

        "Given a long file being read again on a slow device"
            .x(async () =>
            {
                await device.Write("Ideas").ChooseFileAsync("Ideas", "old.md", Device.InWindows1252(string.Concat(Enumerable.Repeat(Umlauts, 60))));
                device.StartReadingAgainSlowly(TextEncoding.Turkish);
            });

        "When the user closes the sheet"
            .x(async () =>
            {
                device.CloseTheSheet();
                await device.FinishItAsync();
            });

        "Then it stays closed"
            .x(() => (device.ImportSheet, device.ImportPhase).ShouldBe((null, null)));
    }

    private static string EncodingOf(Device device) => device.ImportOffer.Encoding.Match(
        () => "unicode",
        name => $"named {name.Text}",
        guess => $"guessed {guess.Chosen}, {guess.List}: {guess.Words.Text}");
}
