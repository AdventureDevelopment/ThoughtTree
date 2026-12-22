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
    [InlineData("types a title", "Done")]
    [InlineData("writes a note in Focus", "Back")]
    [InlineData("captures", "CloseCapture")]
    [InlineData("drags a line", "Drop")]
    [InlineData("has the item menu open", "CloseItemMenu")]
    [InlineData("has More open", "CloseMore")]
    [InlineData("has the export sheet open", "CloseTheSheet")]
    public void D_204_A_file_that_arrives_while_the_user_does_something_else_waits(string activity, string end)
    {
        var device = new Device();
        string? meanwhile = null;
        ImportPhase? phase = null;

        $"Given the picker was open for 'Ideas' and the user now {activity}"
            .x(() => Start(activity, device.Write("Ideas", "Books").OpenThePicker("Ideas")));

        $"When the file arrives, and the user then ends it ({end})"
            .x(async () =>
            {
                device.AnswerTheFirstPicker("new.md", File);
                await device.FinishItAsync();
                (meanwhile, phase) = (device.ImportSheet, device.ImportPhase);
                End(end, device);
            });

        "Then the sheet waited"
            .x(() => (meanwhile, phase).ShouldBe((null, ImportPhase.Waiting)));

        "And opens as soon as nothing else is open"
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
    [InlineData("imports the first file")]
    [InlineData("closes the sheet")]
    [InlineData("goes Back")]
    public void D_204_A_second_file_no_longer_arrives_once_its_sheet_is_gone(string action)
    {
        var device = new Device();

        "Given the sheet of 'new.md', and the picker opened from it"
            .x(async () =>
            {
                await device.Write("Ideas").ChooseFileAsync("Ideas", "new.md", File);
                device.OpenThePickerFromTheSheet();
            });

        $"When the user {action}, and the second file arrives"
            .x(async () =>
            {
                await LeaveTheSheetAsync(action, device);
                device.AnswerTheFirstPicker("other.md", OtherFile);
                await device.FinishItAsync();
            });

        "Then no sheet opens"
            .x(() => (device.ImportSheet, device.ImportPhase).ShouldBe((null, null)));
    }

    [Scenario]
    public void D_204_Back_closes_the_sheet_and_going_forward_opens_nothing()
    {
        var device = new Device();
        var afterBack = device.ImportSheet;

        "Given the sheet of a file"
            .x(async () => await device.Write("Ideas").ChooseFileAsync("Ideas", "new.md", File));

        "When the user goes back and then forward"
            .x(() =>
            {
                afterBack = device.GoBackFromTheSheet().ImportSheet;
                device.GoForwardToTheFileSheet();
            });

        "Then the sheet is closed, stays closed, and nothing is added"
            .x(() => (afterBack, device.ImportSheet, device.Outline).ShouldBe((null, null, "- Ideas")));
    }

    [Scenario]
    public void D_204_Reading_a_large_file_shows_itself_after_half_a_second_and_can_be_cancelled()
    {
        var device = new Device();
        var shown = new List<bool>();

        "Given a long file being read on a slow device"
            .x(() => device.Write("Ideas").StartReadingASlowFile("Ideas", "long.md", LongFile));

        "When half a second passes and the user cancels"
            .x(async () =>
            {
                shown.Add(device.ShowsTheImportBand);
                await device.LetItGoOnAsync(3);
                shown.Add(device.ShowsTheImportBand);
                device.CancelImport();
                await device.FinishItAsync();
            });

        "Then the band came only then"
            .x(() => shown.ShouldBe([false, true]));

        "And no sheet opens"
            .x(() => (device.ImportSheet, device.ImportPhase).ShouldBe((null, null)));
    }

    private static void Start(string activity, Device device) => _ = activity switch
    {
        "types a title" => device.Edit("Books").Type("Books to read"),
        "writes a note in Focus" => device.Focus("Books").TypeInNote("A"),
        "captures" => device.Capture(),
        "drags a line" => device.Lift("Books"),
        "has the item menu open" => device.OpenItemMenu(),
        "has More open" => device.OpenMore(),
        "has the export sheet open" => device.OpenExportOfTheSelection(),
        _ => throw new ArgumentOutOfRangeException(nameof(activity)),
    };

    private static void End(string end, Device device) => _ = end switch
    {
        "Done" => device.Done(),
        "Back" => device.GoBack(),
        "CloseCapture" => device.CloseCapture(),
        "Drop" => device.Drop(),
        "CloseItemMenu" => device.CloseItemMenu(),
        "CloseMore" => device.CloseMore(),
        "CloseTheSheet" => device.CloseTheSheet(),
        _ => throw new ArgumentOutOfRangeException(nameof(end)),
    };

    private static async Task LeaveTheSheetAsync(string action, Device device)
    {
        switch (action)
        {
            case "imports the first file":
                await device.ImportAsync();
                break;
            case "closes the sheet":
                device.CloseTheSheet();
                break;
            default:
                device.GoBackFromTheSheet();
                break;
        }
    }
}
