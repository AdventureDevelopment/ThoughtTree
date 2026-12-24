using LambdaTale;
using ThoughtTree.Client.App.Specs.Support;
using ThoughtTree.Testing.Outline;

namespace ThoughtTree.Client.App.Specs.Import;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-041")]
[Trait("ADR", "ADR-067")]
public sealed class CancellingAnImportSpecs
{
    [Scenario]
    public void D_180_Cancel_leaves_everything_as_it_was()
    {
        var device = new Device();
        var progress = "";

        "Given a file with 300 items being added to 'Ideas' on a slow device"
            .x(async () =>
            {
                await device.Write("Ideas").ChooseFileAsync("Ideas", "many.opml", OpmlText.Wide("Many", 299));
                device.StartASlowImport();
                device.LetItGoOn(2);
            });

        "When the user cancels"
            .x(async () =>
            {
                progress = device.ImportProgress;
                device.CancelImport();
                await device.FinishItAsync();
            });

        "Then the band had counted the items"
            .x(() => progress.ShouldBe("150 of 300"));

        "And nothing is added, and nothing says so"
            .x(() => (device.Outline, device.Message, device.ImportPhase).ShouldBe(("- Ideas", null, null)));
    }

    [Scenario]
    public void D_204_Cancel_drops_a_file_that_waits_for_the_user()
    {
        var device = new Device();

        "Given a file that waits while the user types"
            .x(async () =>
            {
                device.Write("Ideas").OpenThePicker("Ideas").Edit("Ideas").AnswerTheFirstPicker("new.md", "# New\n");
                await device.FinishItAsync();
            });

        "When the user cancels it and ends typing"
            .x(() => device.CancelImport().Done());

        "Then no sheet opens"
            .x(() => (device.ImportSheet, device.ImportPhase).ShouldBe((null, null)));
    }

    [Scenario]
    public void D_204_Cancel_ends_reading_a_large_file()
    {
        var device = new Device();
        var longFile = "---\nthoughttree-document: 1\n---\n" + string.Concat(Enumerable.Repeat("\n# New\n", 100));

        "Given a long file being read on a slow device for longer than half a second"
            .x(() => device.Write("Ideas").StartReadingASlowFile("Ideas", "long.md", longFile).LetItGoOn(3));

        "When the user cancels"
            .x(async () =>
            {
                device.CancelImport();
                await device.FinishItAsync();
            });

        "Then no sheet opens"
            .x(() => (device.ImportSheet, device.ImportPhase).ShouldBe((null, null)));
    }
}
