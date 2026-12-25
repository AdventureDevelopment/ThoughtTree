using LambdaTale;
using ThoughtTree.Client.App.Import;
using ThoughtTree.Client.App.Specs.Support;

namespace ThoughtTree.Client.App.Specs.Import;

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
            .x(() => device.LinesWithoutTime.Where(line => IsAStep(line) || line.StartsWith("app.item.create count", StringComparison.Ordinal)).ShouldBe(
            [
                "app.import.choose.start",
                "app.import.choose.end outcome=chosen",
                "app.import.fetch.start size=0.0MB",
                "app.import.fetch.end",
                "app.import.read.start",
                "app.import.read.end outcome=done format=markdown items=3",
                "app.import.add.start items=3 into=empty memory=80.0MB",
                "app.item.create count=3",
                "app.import.add.end outcome=done memory=80.0MB",
            ]));

        "And the message is there by its kind only"
            .x(() => device.LinesWithoutTime.ShouldContain("app.page.show-message kind=imported"));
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
            .x(() => device.LinesWithoutTime.SkipWhile(line => !line.StartsWith("app.import.read.end", StringComparison.Ordinal)).ShouldContain(line => line.StartsWith("app.page.draw", StringComparison.Ordinal)));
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
            .x(() => device.LinesWithoutTime.SkipWhile(line => !line.StartsWith("app.import.read.end outcome=refused", StringComparison.Ordinal)).ShouldContain(line => line.StartsWith("app.page.draw", StringComparison.Ordinal)));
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
            .x(() => device.Log.ShouldContain("app.import.add.progress items="));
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
            .x(() => device.LinesWithoutTime.ShouldContain("app.import.choose.end outcome=closed"));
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
            .x(() => device.LinesWithoutTime.ShouldContain("app.import.read.end outcome=refused reason=empty"));
    }
    [Scenario]
    public void D_205_A_file_that_is_too_large_ends_the_fetch()
    {
        Device device = default!;

        "Given a preview with 'Ideas'"
            .x(async () => device = (await Device.InAPreviewAsync()).Write("Ideas"));

        "When the user chooses a file that is too large"
            .x(async () => await device.ChooseAsync("Ideas", ChosenFile.TooLarge(new ChosenFileName("huge.md"), new ByteCount(300 * 1024 * 1024))));

        "Then the fetch ends with the refusal, and no reading is named"
            .x(() => device.LinesWithoutTime.Where(IsAStep).ShouldBe(
                ["app.import.choose.start", "app.import.choose.end outcome=chosen", "app.import.fetch.start size=300.0MB", "app.import.fetch.end outcome=refused reason=too-large"]));
    }

    [Scenario]
    public void D_205_Another_encoding_is_a_reading_of_its_own()
    {
        Device device = default!;
        var before = 0;

        "Given a preview with a file whose encoding had to be guessed"
            .x(async () =>
            {
                device = (await Device.InAPreviewAsync()).Write("Ideas");
                await device.ChooseFileAsync("Ideas", "umlauts.md", Device.InWindows1252("# Gärten\n"));
                before = device.LinesWithoutTime.Count;
            });

        "When the user chooses another encoding"
            .x(async () => await device.ReadAgainAsync(TextEncoding.CentralEuropean));

        "Then its reading has a start and an end"
            .x(() => device.LinesWithoutTime.Skip(before).Where(IsAStep).ShouldBe(["app.import.read.start", "app.import.read.end outcome=done format=markdown items=1"]));
    }

    [Scenario]
    public void D_205_Cancelled_while_the_picker_is_open_the_choice_ends_there()
    {
        Device device = default!;

        "Given a preview with the picker open for 'Ideas' and the import cancelled"
            .x(async () => device = (await Device.InAPreviewAsync()).Write("Ideas").OpenThePicker("Ideas").CancelImport());

        "When the user still chooses a file"
            .x(() => device.AnswerTheFirstPicker("late.md", "# Late\n"));

        "Then the choice ended with the cancelling, and nothing else began"
            .x(() => device.LinesWithoutTime.Where(IsAStep).ShouldBe(["app.import.choose.start", "app.import.choose.end outcome=cancelled"]));
    }

    [Scenario]
    public void D_205_A_renamed_file_is_logged_by_what_is_in_it()
    {
        Device device = default!;

        "Given a preview with 'Ideas'"
            .x(async () => device = (await Device.InAPreviewAsync()).Write("Ideas"));

        "When the user chooses an outline in OPML whose name ends in .md"
            .x(async () => await device.ChooseFileAsync("Ideas", "garden.md", "<opml version=\"2.0\"><body><outline text=\"Garden\"/></body></opml>"));

        "Then the log names OPML"
            .x(() => device.LinesWithoutTime.ShouldContain("app.import.read.end outcome=done format=opml items=1"));
    }

    [Scenario]
    public void D_205_A_cancelled_import_ends_the_step_it_was_in()
    {
        Device device = default!;

        "Given a preview with a slow import of 400 thoughts into 'Ideas'"
            .x(async () =>
            {
                device = (await Device.InAPreviewAsync()).Write("Ideas");
                await device.ChooseFileAsync("Ideas", "many.md", string.Concat(Enumerable.Range(1, 400).Select(number => $"# Thought {number}\n\n")));
                device.StartASlowImport();
            });

        "When the user cancels it"
            .x(async () => await device.CancelImport().FinishItAsync());

        "Then the adding ends once, as cancelled"
            .x(() => device.LinesWithoutTime.Where(line => line.StartsWith("app.import.add.end", StringComparison.Ordinal)).ShouldBe(["app.import.add.end outcome=cancelled memory=80.0MB"]));
    }

    private static bool IsAStep(string line) => line.StartsWith("app.import.", StringComparison.Ordinal) && line.Split(' ')[0].Count(sign => sign == '.') == 3;
}
