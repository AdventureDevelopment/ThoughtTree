using LambdaTale;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Client.App.Specs.Support;

namespace ThoughtTree.Client.App.Specs.Export;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-041")]
public sealed class ClosingTheExportSheetSpecs
{
    [Scenario]
    public void D_180_Closing_the_sheet_exports_nothing_and_returns_to_the_item()
    {
        var device = new Device();

        "Given the export of 'Ideas' open"
            .x(() => device.Write("Ideas").OpenExport("Ideas"));

        "When the user closes the sheet"
            .x(() => device.CloseTheSheet());

        "Then nothing is saved, and 'Ideas' is selected with the keyboard on its line"
            .x(() =>
            {
                device.ExportSheet.ShouldBeNull();
                device.SavedFiles.ShouldBeEmpty();
                device.Selected.ShouldBe("Ideas");
                device.KeyboardTarget.ShouldBe(KeyboardTarget.Line);
            });
    }

    [Scenario]
    public void D_180_The_devices_back_closes_the_sheet_and_keeps_the_page()
    {
        var device = new Device();

        "Given Focus on 'Ideas' with the export of 'Draft' inside it open"
            .x(() => device.Write("Ideas", "  Draft").Focus("Ideas").OpenExport("Draft"));

        "When the user goes back with the device"
            .x(() => device.GoBackFromTheSheet());

        "Then the sheet is closed and the page still shows 'Ideas'"
            .x(() =>
            {
                device.ExportSheet.ShouldBeNull();
                device.FocusTitle.ShouldBe("Ideas");
            });
    }

    [Scenario]
    public void D_180_Going_forward_after_the_sheet_was_closed_opens_nothing()
    {
        var device = new Device();

        "Given the export of 'Ideas' closed by going back"
            .x(() => device.Write("Ideas").OpenExport("Ideas").GoBackFromTheSheet());

        "When the user goes forward with the browser"
            .x(() => device.GoForwardToTheExportSheet());

        "Then neither the export sheet nor the capture sheet is open"
            .x(() =>
            {
                device.ExportSheet.ShouldBeNull();
                device.CaptureSheet.ShouldBeNull();
            });
    }

    [Scenario]
    public void D_180_Closing_the_sheet_after_a_visit_to_another_app_returns_to_the_item()
    {
        var device = new Device();

        "Given the export of 'Ideas' open after the user left the app and came back"
            .x(() => device.Write("Ideas").OpenExport("Ideas").LeavePage().ReturnToPage(KeyboardReturn.Usable));

        "When the user closes the sheet"
            .x(() => device.CloseTheSheet());

        "Then no sheet is open and the keyboard is on the line of 'Ideas'"
            .x(() => (device.ExportSheet, device.Selected, device.KeyboardTarget).ShouldBe((null, "Ideas", KeyboardTarget.Line)));
    }

    [Scenario]
    public void D_180_Nothing_is_exported_after_capturing_took_the_place_of_the_sheet()
    {
        var device = new Device();

        "Given the export of 'Ideas' ticked, and capturing started over it"
            .x(() => device.Write("Ideas").OpenExport("Ideas").TickTheWarning().Capture());

        "When the export is confirmed"
            .x(async () => await device.ExportAsync());

        "Then no sheet of an export is open, and nothing is saved"
            .x(() => (device.ExportSheet, device.SavedFiles.Count).ShouldBe((null, 0)));
    }
}
