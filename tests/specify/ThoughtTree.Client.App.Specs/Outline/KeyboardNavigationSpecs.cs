using LambdaTale;
using ThoughtTree.Client.App.Specs.Support;

namespace ThoughtTree.Client.App.Specs.Outline;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-033")]
[Trait("ADR", "ADR-041")]
[Trait("ADR", "ADR-064")]
public sealed class KeyboardNavigationSpecs
{
    [Scenario]
    public void ADR_033_Down_selects_the_next_visible_line_and_Up_the_one_before()
    {
        var phone = new Phone();

        "Given 'Ideas' with the child 'Draft', then 'Reading', with 'Ideas' selected"
            .x(() => phone.Write("Ideas", "  Draft", "Reading").Tap("Ideas"));

        "When the user goes down twice and up once"
            .x(() => phone.Down().Down().Up());

        "Then 'Draft' is selected and holds the focus"
            .x(() =>
            {
                phone.Selected.ShouldBe("Draft");
                phone.Focused.ShouldBe("Draft");
            });
    }

    [Scenario]
    public void ADR_033_Down_with_nothing_selected_selects_the_first_line()
    {
        Phone phone = default!;

        "Given a first start with the tutorial lessons 'Welcome' and 'Ready', nothing selected"
            .x(() => phone = Phone.FirstStart("Welcome", "Ready"));

        "When the user goes down"
            .x(() => phone.Down());

        "Then 'Welcome' is selected"
            .x(() => phone.Selected.ShouldBe("Welcome"));
    }

    [Scenario]
    public void ADR_033_Right_selects_the_first_child_and_Left_the_parent()
    {
        var phone = new Phone();

        "Given 'Ideas' with the children 'Draft' and 'Sketch', with 'Sketch' selected"
            .x(() => phone.Write("Ideas", "  Draft", "  Sketch").Tap("Ideas").Tap("Sketch"));

        "When the user goes left and then right"
            .x(() => phone.Left().Right());

        "Then the first child 'Draft' is selected"
            .x(() => phone.Selected.ShouldBe("Draft"));
    }

    [Scenario]
    public void ADR_033_Home_and_End_select_the_first_and_the_last_visible_line()
    {
        var phone = new Phone();
        var first = "";

        "Given 'Ideas' with the child 'Draft', then 'Reading', with 'Draft' selected"
            .x(() => phone.Write("Ideas", "  Draft", "Reading").Tap("Draft"));

        "When the user goes to the first line, notes it, and then to the last"
            .x(() =>
            {
                first = phone.Home().Selected!;
                phone.End();
            });

        "Then the first was 'Ideas' and 'Reading' is selected"
            .x(() =>
            {
                first.ShouldBe("Ideas");
                phone.Selected.ShouldBe("Reading");
            });
    }

    [Scenario]
    public void D_91_Opening_the_selected_line_edits_its_title()
    {
        var phone = new Phone();

        "Given the items 'Ideas' and 'Reading', with 'Reading' selected"
            .x(() => phone.Write("Ideas", "Reading").Tap("Ideas").Tap("Reading"));

        "When the user opens the selected line"
            .x(() => phone.Open());

        "Then the title of 'Reading' is being edited and its field holds the focus"
            .x(() =>
            {
                phone.Outline.ShouldBe("- Ideas\n- Reading|");
                phone.Focused.ShouldBe("Reading");
            });
    }

    [Scenario]
    public void D_94_When_editing_ends_the_focus_returns_to_the_line()
    {
        var phone = new Phone();

        "Given the items 'Ideas' and 'Reading', with 'Ideas' being edited"
            .x(() => phone.Write("Ideas", "Reading").Tap("Ideas").Tap("Ideas"));

        "When the user presses Escape"
            .x(() => phone.Cancel());

        "Then 'Ideas' is selected and holds the focus"
            .x(() =>
            {
                phone.Selected.ShouldBe("Ideas");
                phone.Focused.ShouldBe("Ideas");
            });
    }

    [Scenario]
    public void ADR_033_The_outline_is_one_tab_stop_on_the_selected_line_or_else_the_first()
    {
        Phone phone = default!;
        var before = "";

        "Given a first start with the tutorial lessons 'Welcome' and 'Ready', nothing selected"
            .x(() => phone = Phone.FirstStart("Welcome", "Ready"));

        "When the user notes the tab stop and then taps 'Ready'"
            .x(() =>
            {
                before = phone.TabStop!;
                phone.Tap("Ready");
            });

        "Then the tab stop moved from 'Welcome' to 'Ready'"
            .x(() =>
            {
                before.ShouldBe("Welcome");
                phone.TabStop.ShouldBe("Ready");
            });
    }
}
