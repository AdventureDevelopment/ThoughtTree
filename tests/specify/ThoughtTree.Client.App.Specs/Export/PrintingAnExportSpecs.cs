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

    [Scenario]
    public void The_events_of_a_save_print_no_title()
    {
        var device = new Device();

        "Given 'Secret' with the export of it open, and every event printed"
            .x(() => device.Write("Secret").OpenExport("Secret").TickTheWarning().PrintWhatHappens());

        "When the user exports it"
            .x(async () => await device.ExportAsync());

        "Then the confirmed export is among them, and none holds the title"
            .x(() =>
            {
                device.PrintedEvents.ShouldContain(text => text.StartsWith("Confirmed export of 1 items"));
                device.PrintedEvents.ShouldAllBe(text => !text.Contains("Secret"));
            });
    }
}
