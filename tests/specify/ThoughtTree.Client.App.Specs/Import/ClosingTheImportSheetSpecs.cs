using LambdaTale;
using ThoughtTree.Client.App.Import;
using ThoughtTree.Client.App.Specs.Support;

namespace ThoughtTree.Client.App.Specs.Import;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-041")]
[Trait("ADR", "ADR-080")]
public sealed class ClosingTheImportSheetSpecs
{
    private const string File = "---\nthoughttree-document: 1\n---\n\n# New\n";

    private static readonly string LongText = string.Concat(Enumerable.Repeat("# Gr\u00FC\u00DFe\n\nIm Caf\u00E9\n", 60));

    [Scenario]
    public void D_204_The_device_s_back_closes_the_sheet_and_adds_nothing()
    {
        var device = new Device();

        "Given the sheet of a file"
            .x(async () => await device.Write("Ideas").ChooseFileAsync("Ideas", "new.md", File));

        "When the user goes back"
            .x(() => device.GoBackFromTheSheet());

        "Then the sheet is closed and nothing is added"
            .x(() => (device.ImportSheet, device.Outline).ShouldBe((null, "- Ideas")));
    }

    [Scenario]
    public void D_204_Going_forward_after_the_sheet_was_closed_opens_nothing()
    {
        var device = new Device();

        "Given the sheet of a file, closed by going back"
            .x(async () =>
            {
                await device.Write("Ideas").ChooseFileAsync("Ideas", "new.md", File);
                device.GoBackFromTheSheet();
            });

        "When the user goes forward"
            .x(() => device.GoForwardToTheImportSheet());

        "Then the sheet stays closed and nothing is added"
            .x(() => (device.ImportSheet, device.Outline).ShouldBe((null, "- Ideas")));
    }

    [Scenario]
    public void D_204_Closing_the_sheet_ends_reading_again()
    {
        var device = new Device();

        "Given a long file being read again on a slow device"
            .x(async () =>
            {
                await device.Write("Ideas").ChooseFileAsync("Ideas", "old.md", Device.InWindows1252(LongText));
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
}
