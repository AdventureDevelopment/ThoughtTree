using LambdaTale;
using ThoughtTree.Client.App.Import;
using ThoughtTree.Client.App.Specs.Support;

namespace ThoughtTree.Client.App.Specs.Export;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-041")]
[Trait("ADR", "ADR-080")]
public sealed class WaitingBehindTheExportSpecs
{
    private const string File = "---\nthoughttree-document: 1\n---\n\n# New\n";

    [Scenario]
    public void D_204_A_file_that_waited_behind_the_item_menu_still_waits_behind_the_export()
    {
        var device = new Device();

        "Given a file that waits while the item menu of 'Ideas' is open"
            .x(async () =>
            {
                device.Write("Ideas").OpenThePicker("Ideas").OpenItemMenu().AnswerTheFirstPicker("new.md", File);
                await device.FinishItAsync();
            });

        "When the user opens the export from the menu"
            .x(() => device.OpenExportOfTheSelection());

        "Then only the export sheet is open, and the file still waits"
            .x(() => (device.ImportSheet, device.ImportPhase, device.ExportSheet?.Subject.Text).ShouldBe((null, ImportPhase.Waiting, "Ideas")));
    }

    [Scenario]
    public void D_204_A_file_that_waited_behind_the_export_opens_its_sheet_when_the_user_goes_back()
    {
        var device = new Device();

        "Given a file that waits while the export of 'Ideas' is open"
            .x(async () =>
            {
                device.Write("Ideas").OpenThePicker("Ideas").OpenExportOfTheSelection().AnswerTheFirstPicker("new.md", File);
                await device.FinishItAsync();
            });

        "When the user goes back with the device"
            .x(() => device.GoBackFromTheSheet());

        "Then the sheet of the file opens, and the export is closed"
            .x(() =>
            {
                device.ImportSheet.ShouldStartWith("new.md into Ideas");
                device.ExportSheet.ShouldBeNull();
            });
    }
}
