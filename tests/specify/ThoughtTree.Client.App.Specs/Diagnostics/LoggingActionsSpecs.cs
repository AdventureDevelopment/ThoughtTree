using LambdaTale;
using ThoughtTree.Client.App.Diagnostics;
using ThoughtTree.Client.App.Specs.Support;

namespace ThoughtTree.Client.App.Specs.Diagnostics;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-051")]
public sealed class LoggingActionsSpecs
{
    [Scenario]
    public void D_205_A_tap_is_logged_with_its_command_its_part_and_its_row_and_then_what_is_on_screen()
    {
        Device device = default!;

        "Given a preview with 'Ideas' that has 'Draft' inside"
            .x(async () => device = (await Device.InAPreviewAsync()).Write("Ideas", "  Draft"));

        "When the user taps the mark of 'Ideas' in the second row"
            .x(() => device.TapOn("mark-arrow", phone => phone.TapArrowOf("Ideas"), row: 2));

        "Then the log says so, that one item was collapsed, and how many rows are shown"
            .x(() => device.LinesWithoutTime.TakeLast(3).ShouldBe(["user.item.toggle by=tap on=mark-arrow row=2", "app.item.collapse items=1", "app.page.draw rows=2"], ignoreOrder: true));
    }

    [Scenario]
    public void D_205_When_the_app_was_finished_stands_before_the_picture()
    {
        Device device = default!;

        "Given a preview with 'Ideas' that has 'Draft' inside"
            .x(async () => device = (await Device.InAPreviewAsync()).Write("Ideas", "  Draft").Wait(TimeSpan.FromSeconds(5)));

        "When the user collapses 'Ideas', and the browser needs 0.4 seconds to show it"
            .x(() => device.TapArrowOf("Ideas").DrawAfter(TimeSpan.FromSeconds(0.4)));

        "Then the log has both moments"
            .x(() => device.LogLines.TakeLast(2).ShouldBe(["5.000 app.page.finish", "5.400 app.page.draw rows=2"]));
    }

    [Scenario]
    public void D_205_A_tap_that_nothing_took_is_logged_as_without_effect()
    {
        Device device = default!;

        "Given a preview"
            .x(async () => device = await Device.InAPreviewAsync());

        "When the user taps an empty place of the bottom bar"
            .x(() => device.TapOn("bottom-bar", _ => { }));

        "Then the log says that the tap had no effect"
            .x(() => device.LinesWithoutTime[^1].ShouldBe("user.page.tap-without-effect by=tap on=bottom-bar"));
    }

    [Scenario]
    public void D_205_Repeated_taps_stay_one_line_each()
    {
        Device device = default!;

        "Given a preview with 'Ideas' that has 'Draft' inside"
            .x(async () => device = (await Device.InAPreviewAsync()).Write("Ideas", "  Draft"));

        "When the user taps the mark of 'Ideas' three times"
            .x(() => Enumerable.Range(0, 3).ToList().ForEach(_ => device.TapOn("mark-arrow", phone => phone.TapArrowOf("Ideas"), row: 2)));

        "Then the log has three lines for it"
            .x(() => device.LinesWithoutTime.Count(line => line == "user.item.toggle by=tap on=mark-arrow row=2").ShouldBe(3));
    }

    [Scenario]
    public void D_205_A_held_key_is_one_line_with_its_number_of_repeats()
    {
        Device device = default!;

        "Given a preview with four items"
            .x(async () => device = (await Device.InAPreviewAsync()).Write("One", "Two", "Three", "Four"));

        "When the user holds the up arrow for three repeats"
            .x(() => device.HoldKeyOn("node", repeats: 3, phone => phone.Up()));

        "Then the log has one line that counts four and says until when"
            .x(() => device.LinesWithoutTime.Where(line => line.StartsWith("user.outline.select-above", StringComparison.Ordinal)).ShouldBe(["user.outline.select-above by=key on=node count=4 until=0.150"]));
    }

    [Scenario]
    public void D_205_A_tap_the_app_answers_late_says_how_long_it_waited()
    {
        Device device = default!;

        "Given a preview"
            .x(async () => device = await Device.InAPreviewAsync());

        "When the app takes a tap on More 1.9 seconds late"
            .x(() => device.TapLateOn("more", TimeSpan.FromSeconds(1.9), phone => phone.OpenMore()));

        "Then the line says so"
            .x(() => device.LinesWithoutTime.ShouldContain("user.menu.open-more by=tap on=more waited=1.9s"));
    }

    [Scenario]
    public void D_205_Typing_is_one_line_when_it_ends_without_what_was_typed()
    {
        Device device = default!;

        "Given a preview with a new item being typed"
            .x(async () => device = (await Device.InAPreviewAsync()).AddHere().Type("Sec").Type("Secret"));

        "When the edit ends after 6.4 seconds"
            .x(() => device.Report(page => page.Edited(InputKind.Touch, LogWord.Of("item-title"), TimeSpan.FromSeconds(6.4), TimeSpan.FromMilliseconds(120))));

        "Then the log has one line for it and nothing of the text"
            .x(() =>
            {
                device.LinesWithoutTime[^1].ShouldBe("user.page.write by=touch on=item-title lasted=6.4s slowest=0.12s");
                device.Log.ShouldNotContain("type");
                device.Log.ShouldNotContain("Secret");
            });
    }

    [Scenario]
    public void D_205_Arriving_on_a_page_is_one_line_whatever_it_closes()
    {
        Device device = default!;

        "Given a preview with the export of 'Ideas' open"
            .x(async () => device = (await Device.InAPreviewAsync()).Write("Ideas").OpenExport("Ideas"));

        "When the user goes back with the device"
            .x(() => device.GoBackFromTheSheet());

        "Then the log has one line after the opening, besides what is on screen"
            .x(() => device.LinesWithoutTime.Reverse().TakeWhile(line => !line.StartsWith("app.export.open", StringComparison.Ordinal)).Where(line => !line.StartsWith("app.page.draw", StringComparison.Ordinal)).ShouldBe(["app.page.arrive"]));
    }

    [Scenario]
    public void D_205_Switched_off_again_nothing_new_is_added_and_the_lines_stay()
    {
        Device device = default!;
        var kept = "";

        "Given the log switched on and off again"
            .x(async () =>
            {
                device = await (await Device.InProductionAsync()).OpenAppLog().SwitchTheLogAsync();
                await device.SwitchTheLogAsync();
                kept = device.Log;
            });

        "When the user goes on working"
            .x(() => device.CloseTheSheet().Write("Ideas"));

        "Then the log is as it was, with the switching off as its last line"
            .x(() =>
            {
                device.Log.ShouldBe(kept);
                device.LinesWithoutTime[^1].ShouldBe("app.log.switch-off");
            });
    }
}
