using LambdaTale;
using ThoughtTree.Client.App.Specs.Support;

namespace ThoughtTree.Client.App.Specs.Diagnostics;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-051")]
public sealed class LoggingAnImportSpecs
{
    private const string Garden = "# Garden\n\n## Beds\n\n## Paths\n";

    [Scenario]
    public void D_205_An_import_is_logged_step_by_step_with_its_amounts()
    {
        Device device = default!;

        "Given a preview with 'Ideas'"
            .x(async () => device = (await Device.InAPreviewAsync()).Write("Ideas"));

        "When the user imports a file with three thoughts into it"
            .x(async () => await device.ImportFileAsync("Ideas", "garden.md", Garden));

        "Then the log has the start and the end of each step, and the created items as one line"
            .x(() => device.LoggedNames.Where(line => line.StartsWith("import.", StringComparison.Ordinal) || line.StartsWith("item.created count", StringComparison.Ordinal)).ShouldBe(
            [
                "import.choose.start",
                "import.choose.end outcome=chosen",
                "import.fetch.start size=0.0MB",
                "import.fetch.end",
                "import.read.start format=markdown",
                "import.read.end outcome=done items=3",
                "import.add.start items=3 into=empty memory=80.0MB",
                "item.created count=3",
                "import.add.end outcome=done memory=80.0MB",
            ]));

        "And the message is there by its kind only"
            .x(() => device.LoggedNames.ShouldContain("app.message kind=imported"));
    }

    [Scenario]
    public void D_205_When_the_sheet_with_the_file_shows_is_logged()
    {
        Device device = default!;

        "Given a preview with a file chosen for 'Ideas'"
            .x(async () =>
            {
                device = (await Device.InAPreviewAsync()).Write("Ideas").Draw();
                await device.ChooseFileAsync("Ideas", "garden.md", Garden);
            });

        "When the browser shows the sheet"
            .x(() => device.Draw());

        "Then the log says so after the end of the reading"
            .x(() => device.LoggedNames.SkipWhile(line => !line.StartsWith("import.read.end", StringComparison.Ordinal)).ShouldContain(line => line.StartsWith("app.drawn", StringComparison.Ordinal)));
    }

    [Scenario]
    public void D_205_When_the_sheet_that_refuses_a_file_shows_is_logged()
    {
        Device device = default!;

        "Given a preview with a file chosen for 'Ideas' that holds nothing to read"
            .x(async () =>
            {
                device = (await Device.InAPreviewAsync()).Write("Ideas").Draw();
                await device.ChooseFileAsync("Ideas", "garden.md", "");
            });

        "When the browser shows the sheet"
            .x(() => device.Draw());

        "Then the log says so after the refusal"
            .x(() => device.LoggedNames.SkipWhile(line => !line.StartsWith("import.read.end outcome=refused", StringComparison.Ordinal)).ShouldContain(line => line.StartsWith("app.drawn", StringComparison.Ordinal)));
    }

    [Scenario]
    public void D_205_A_slow_import_says_how_far_it_came()
    {
        Device device = default!;

        "Given a preview with a file of 400 thoughts chosen for 'Ideas'"
            .x(async () =>
            {
                device = (await Device.InAPreviewAsync()).Write("Ideas");
                await device.ChooseFileAsync("Ideas", "many.md", string.Concat(Enumerable.Range(1, 400).Select(number => $"# Thought {number}\n\n")));
            });

        "When the import has gone on for more than a second"
            .x(() => device.StartASlowImport().LetItGoOn(slices: 8).Wait(TimeSpan.Zero));

        "Then the log says how many thoughts were added so far"
            .x(() => device.Log.ShouldContain("import.add.progress items="));
    }

    [Scenario]
    public void D_205_Closing_the_picker_is_logged()
    {
        Device device = default!;

        "Given a preview with the picker open for 'Ideas'"
            .x(async () => device = (await Device.InAPreviewAsync()).Write("Ideas").OpenThePicker("Ideas"));

        "When the user closes it without a file"
            .x(() => device.CloseTheFirstPicker());

        "Then the log says that it was closed"
            .x(() => device.LoggedNames.ShouldContain("import.choose.end outcome=closed"));
    }

    [Scenario]
    public void D_205_A_refused_file_is_logged_with_the_kind_of_reason()
    {
        Device device = default!;

        "Given a preview with 'Ideas'"
            .x(async () => device = (await Device.InAPreviewAsync()).Write("Ideas"));

        "When the user chooses a file without thoughts"
            .x(async () => await device.ChooseFileAsync("Ideas", "empty.md", ""));

        "Then the log says that it was refused, and why"
            .x(() => device.LoggedNames.ShouldContain("import.read.end outcome=refused reason=empty"));
    }
}
