using LambdaTale;
using ThoughtTree.Client.App.Import;
using ThoughtTree.Client.App.Specs.Support;

namespace ThoughtTree.Client.App.Specs.Import;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-041")]
[Trait("ADR", "ADR-080")]
public sealed class ChoosingAFileSpecs
{
    private const string File = "---\nthoughttree-document: 1\n---\n\n# New\n";

    private const string OtherFile = "---\nthoughttree-document: 1\n---\n\n# Other\n";

    private static readonly string LongFile = "---\nthoughttree-document: 1\n---\n" + string.Concat(Enumerable.Repeat("\n# New\n", 100));

    private static readonly Dictionary<string, (Action<Device> Start, Action<Device> End)> Activities = new()
    {
        ["types a title"] = (device => device.Edit("Books").Type("Books to read"), device => device.Done()),
        ["writes a note in Focus"] = (device => device.Focus("Books").TypeInNote("A"), device => device.GoBack()),
        ["captures"] = (device => device.Capture(), device => device.CloseCapture()),
        ["drags a line"] = (device => device.Lift("Books"), device => device.Drop()),
        ["has the item menu open"] = (device => device.OpenItemMenu(), device => device.CloseItemMenu()),
        ["has More open"] = (device => device.OpenMore(), device => device.CloseMore()),
        ["has the export sheet open"] = (device => device.OpenExportOfTheSelection(), device => device.CloseTheSheet()),
    };

    private static readonly Dictionary<string, Func<Device, Task>> WaysOutOfTheSheet = new()
    {
        ["imported the first file"] = device => device.ImportAsync(),
        ["closed the sheet"] = device => Task.FromResult(device.CloseTheSheet()),
        ["went back"] = device => Task.FromResult(device.GoBackFromTheSheet()),
    };

    public static TheoryData<string> ActivityNames => [.. Activities.Keys];

    public static TheoryData<string> WayOutNames => [.. WaysOutOfTheSheet.Keys];

    [Scenario]
    public void D_204_Closing_the_picker_changes_nothing()
    {
        var device = new Device();

        "Given the picker open for 'Ideas'"
            .x(() => device.Write("Ideas").OpenThePicker("Ideas"));

        "When the user closes it"
            .x(async () =>
            {
                device.CloseTheFirstPicker();
                await device.FinishItAsync();
            });

        "Then no sheet opens and 'Ideas' stays selected"
            .x(() => (device.ImportSheet, device.Selected, device.ImportPhase).ShouldBe((null, "Ideas", null)));
    }

    [Scenario]
    [MemberData(nameof(ActivityNames))]
    public void D_204_A_file_that_arrives_while_the_user_does_something_else_waits(string activity)
    {
        var device = new Device();

        $"Given the picker was open for 'Ideas' and the user now {activity}"
            .x(() => Activities[activity].Start(device.Write("Ideas", "Books").OpenThePicker("Ideas")));

        "When the file arrives"
            .x(async () =>
            {
                device.AnswerTheFirstPicker("new.md", File);
                await device.FinishItAsync();
            });

        "Then the sheet waits"
            .x(() => (device.ImportSheet, device.ImportPhase).ShouldBe((null, ImportPhase.Waiting)));
    }

    [Scenario]
    [MemberData(nameof(ActivityNames))]
    public void D_204_A_waiting_file_opens_its_sheet_as_soon_as_nothing_else_is_open(string activity)
    {
        var device = new Device();

        $"Given a file that arrived for 'Ideas' while the user {activity}"
            .x(async () =>
            {
                Activities[activity].Start(device.Write("Ideas", "Books").OpenThePicker("Ideas"));
                device.AnswerTheFirstPicker("new.md", File);
                await device.FinishItAsync();
            });

        "When the user ends that"
            .x(() => Activities[activity].End(device));

        "Then the sheet opens"
            .x(() => device.ImportSheet.ShouldBe("new.md into Ideas: 1 items, 0 with a note, 1 imported, first in Ideas"));
    }

    [Scenario]
    public void D_204_A_file_that_arrives_on_the_focus_page_opens_its_sheet_there()
    {
        var device = new Device();

        "Given the picker was open for 'Ideas' and the user is now in Focus without writing"
            .x(() => device.Write("Ideas").OpenThePicker("Ideas").Focus("Ideas").Done());

        "When the file arrives"
            .x(async () =>
            {
                device.AnswerTheFirstPicker("new.md", File);
                await device.FinishItAsync();
            });

        "Then the sheet opens"
            .x(() => device.ImportSheet.ShouldStartWith("new.md into Ideas"));
    }

    [Scenario]
    public void D_204_A_newer_picker_ends_the_older_one()
    {
        var device = new Device();

        "Given two pickers opened one after the other"
            .x(() => device.Write("Ideas").OpenThePicker("Ideas").OpenThePickerAgain());

        "When the first file arrives after all"
            .x(() => device.AnswerTheFirstPicker("old.md", File));

        "Then no sheet opens"
            .x(() => device.ImportSheet.ShouldBeNull());
    }

    [Scenario]
    public void D_204_Another_file_replaces_the_sheet_it_was_chosen_from()
    {
        var device = new Device();

        "Given the sheet of 'new.md'"
            .x(async () => await device.Write("Ideas").ChooseFileAsync("Ideas", "new.md", File));

        "When the user chooses 'other.md' from it"
            .x(async () =>
            {
                device.OpenThePickerFromTheSheet().AnswerTheFirstPicker("other.md", OtherFile);
                await device.FinishItAsync();
            });

        "Then the sheet is about 'other.md'"
            .x(() => device.ImportSheet.ShouldStartWith("other.md into Ideas"));
    }

    [Scenario]
    public void D_204_Closing_the_picker_opened_from_a_sheet_leaves_the_sheet()
    {
        var device = new Device();

        "Given the sheet of 'new.md', and the picker opened from it"
            .x(async () =>
            {
                await device.Write("Ideas").ChooseFileAsync("Ideas", "new.md", File);
                device.OpenThePickerFromTheSheet();
            });

        "When the user closes the picker"
            .x(async () =>
            {
                device.CloseTheFirstPicker();
                await device.FinishItAsync();
            });

        "Then the sheet is still about 'new.md'"
            .x(() => device.ImportSheet.ShouldStartWith("new.md into Ideas"));
    }

    [Scenario]
    [MemberData(nameof(WayOutNames))]
    public void D_204_A_second_file_no_longer_arrives_once_its_sheet_is_gone(string wayOut)
    {
        var device = new Device();

        $"Given the picker opened from the sheet of 'new.md', and the user then {wayOut}"
            .x(async () =>
            {
                await device.Write("Ideas").ChooseFileAsync("Ideas", "new.md", File);
                device.OpenThePickerFromTheSheet();
                await WaysOutOfTheSheet[wayOut](device);
            });

        "When the second file arrives"
            .x(async () =>
            {
                device.AnswerTheFirstPicker("other.md", OtherFile);
                await device.FinishItAsync();
            });

        "Then no sheet opens"
            .x(() => (device.ImportSheet, device.ImportPhase).ShouldBe((null, null)));
    }

    [Scenario]
    public void D_204_Reading_a_large_file_shows_itself_after_half_a_second()
    {
        var device = new Device();
        var before = true;

        "Given a long file being read on a slow device"
            .x(() => before = device.Write("Ideas").StartReadingASlowFile("Ideas", "long.md", LongFile).ShowsTheImportBand);

        "When half a second passes"
            .x(() => device.LetItGoOn(3));

        "Then the band came only then"
            .x(() => (before, device.ShowsTheImportBand).ShouldBe((false, true)));
    }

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
