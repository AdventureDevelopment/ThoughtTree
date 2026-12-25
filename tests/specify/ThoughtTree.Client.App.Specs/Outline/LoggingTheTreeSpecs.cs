using LambdaTale;
using ThoughtTree.Client.App.Specs.Support;

namespace ThoughtTree.Client.App.Specs.Outline;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-051")]
public sealed class LoggingTheTreeSpecs
{
    [Scenario]
    public void D_205_Tree_events_of_one_kind_in_a_row_are_one_line_with_their_number()
    {
        Device device = default!;
        var before = 0;

        "Given a preview with a text with three headings pasted into the note of 'Ideas'"
            .x(async () =>
            {
                device = (await Device.InAPreviewAsync()).Write("Ideas").Focus("Ideas").TypeInNote("Notes: ").PasteInNote(PastedTexts.WithHeadings);
                before = device.LoggedNames.Count;
            });

        "When the user chooses Turn headings into thoughts"
            .x(() => device.TurnHeadingsIntoThoughts());

        "Then the note that changed is one line, and the three new thoughts are one with their number"
            .x(() => device.LoggedNames.Skip(before).Where(IsOfAnItem).ShouldBe(["item.note-changed", "item.created count=3"]));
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
                before = device.LoggedNames.Count;
            });

        "When the user moves 'Two' up while changing its title"
            .x(() => device.Edit("Two").Type("Second").MoveUp().Done());

        "Then the log has the kinds and nothing of the titles"
            .x(() =>
            {
                device.LoggedNames.Skip(before).Where(IsOfAnItem).ShouldBe(["item.moved", "item.title-changed"], ignoreOrder: true);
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
            .x(() => device.LoggedNames.ShouldContain("tree.shape items=6 levels=3 widest=3"));
    }

    private static bool IsOfAnItem(string line) => line.StartsWith("item.", StringComparison.Ordinal);
}
