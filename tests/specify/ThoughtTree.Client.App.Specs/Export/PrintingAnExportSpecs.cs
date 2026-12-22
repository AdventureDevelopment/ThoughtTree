using LambdaTale;
using ThoughtTree.Client.App.Specs.Support;

namespace ThoughtTree.Client.App.Specs.Export;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-089")]
public sealed class PrintingAnExportSpecs
{
    [Scenario]
    public void The_sheet_and_the_message_print_no_title()
    {
        var device = new Device();
        string?[] printed = [];

        "Given 'Secret' with the export of it open"
            .x(() => device.Write("Secret").OpenExport("Secret").TickTheWarning());

        "When the sheet, and after the export its message, are printed"
            .x(async () =>
            {
                var sheet = device.ExportSheet?.ToString();
                await device.ExportAsync();
                printed = [sheet, device.Message?.ToString()];
            });

        "Then neither holds the title"
            .x(() => printed.ShouldAllBe(text => text != null && !text.Contains("Secret")));
    }
}
