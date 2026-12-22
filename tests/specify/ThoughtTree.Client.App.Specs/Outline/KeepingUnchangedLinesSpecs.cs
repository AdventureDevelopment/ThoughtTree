using LambdaTale;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Client.App.Specs.Support;

namespace ThoughtTree.Client.App.Specs.Outline;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-041")]
public sealed class KeepingUnchangedLinesSpecs
{
    [Scenario]
    public void D_204_A_line_stays_the_same_object_while_nothing_in_its_branch_changes()
    {
        var device = new Device();
        IReadOnlyList<string> changed = [];

        "Given 'Ideas' with 'Draft' inside, 'Books' with 'Novel' inside, and 'Ideas' selected"
            .x(() => device.Write("Ideas", "  Draft", "Books", "  Novel").SelectItem("Ideas"));

        "When the user selects 'Novel'"
            .x(() => changed = device.LinesChangedBy(() => device.SelectItem("Novel")));

        "Then only the lines that lost and got the selection, and the line above them, are new"
            .x(() => changed.ShouldBe(["Ideas", "Books", "Novel"]));
    }

    [Scenario]
    public void D_204_Everything_a_line_shows_of_the_screen_makes_it_a_new_one()
    {
        var device = new Device();
        IReadOnlyList<IReadOnlyList<string>> changed = [];

        "Given 'Ideas' and 'Books', with 'Books' selected"
            .x(() => device.Write("Ideas", "Books").SelectItem("Books"));

        "When its menu opens and closes, and it is edited"
            .x(() => changed =
            [
                device.LinesChangedBy(() => device.OpenItemMenu()),
                device.LinesChangedBy(() => device.CloseItemMenu()),
                device.LinesChangedBy(() => device.Open()),
            ]);

        "Then each time only its own line is new"
            .x(() => changed.ShouldAllBe(titles => titles.Single() == "Books"));
    }
}
