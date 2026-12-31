using LambdaTale;
using ThoughtTree.Client.App.Specs.Support;

namespace ThoughtTree.Client.App.Specs.Outline;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-051")]
public sealed class LoggingTheTreeSpecs
{
    private static readonly string[] StoredEvents = ["app.item.create", "app.item.move", "app.item.change-title", "app.item.change-note"];

    [Scenario]
    public void D_205_Domain_events_of_one_kind_in_a_row_are_one_line_with_their_number()
    {
        Device device = default!;
        var before = 0;

        "Given a preview with a text with three headings pasted into the note of 'Ideas'"
            .x(async () =>
            {
                device = (await Device.InAPreviewAsync()).Write("Ideas").Focus("Ideas").TypeInNote("Notes: ").PasteInNote(PastedTexts.WithHeadings);
                before = device.LinesWithoutTime.Count;
            });

        "When the user chooses Turn headings into thoughts"
            .x(() => device.TurnHeadingsIntoThoughts());

        "Then the note that changed is one line, and the three new thoughts are one with their number"
            .x(() => device.LinesWithoutTime.Skip(before).Where(IsAStoredEvent).ShouldBe(["app.item.change-note", "app.item.create count=3"]));
    }

    [Scenario]
    public void D_205_A_changed_title_and_a_move_are_logged_by_their_kind()
    {
        Device device = default!;
        var before = 0;

        "Given a preview with 'One' and 'Two'"
            .x(async () =>
            {
                device = (await Device.InAPreviewAsync()).Write("One", "Two");
                before = device.LinesWithoutTime.Count;
            });

        "When the user moves 'Two' up while changing its title"
            .x(() => device.Edit("Two").Type("Second").MoveUp().Done());

        "Then the log has the kinds and nothing of the titles"
            .x(() =>
            {
                device.LinesWithoutTime.Skip(before).Where(IsAStoredEvent).ShouldBe(["app.item.move", "app.item.change-title"], ignoreOrder: true);
                device.Log.ShouldNotContain("Second");
            });
    }

    [Scenario]
    public void D_205_The_size_of_the_tree_names_its_levels_and_its_widest_place()
    {
        Device device = default!;

        "Given the app log open and off, in a tree of three levels with three items in one place"
            .x(async () => device = (await Device.InProductionAsync()).Write("Ideas", "  One", "    Deep", "  Two", "  Three").OpenAppLog());

        "When the user switches it on"
            .x(async () => await device.SwitchTheLogAsync());

        "Then the log has the numbers of the tree, with the inbox"
            .x(() => device.LinesWithoutTime.ShouldContain("app.log.describe-tree items=6 levels=3 widest=3"));
    }

    private static bool IsAStoredEvent(string line) => StoredEvents.Contains(line.Split(' ')[0]);
}
