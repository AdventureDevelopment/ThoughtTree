using LambdaTale;
using ThoughtTree.Client.App.Specs.Support;

namespace ThoughtTree.Client.App.Specs.Outline;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-041")]
[Trait("ADR", "ADR-064")]
public sealed class IndentingSpecs
{
    [Scenario]
    public void D_2_Indenting_makes_the_item_the_last_child_of_the_item_above_it()
    {
        var device = new Device();

        "Given 'Ideas' with the child 'Draft', then 'Sketch' at the top level, being edited"
            .x(() => device.Write("Ideas", "  Draft", "Sketch").Edit("Sketch"));

        "When the user indents and is done"
            .x(() => device.Indent().Done());

        "Then 'Sketch' is the last child of 'Ideas'"
            .x(() => device.Outline.ShouldBe("- Ideas\n  - Draft\n  - Sketch"));
    }

    [Scenario]
    public void D_2_Indenting_a_new_line_before_typing_nests_it_under_the_line_above()
    {
        var device = new Device();

        "Given a tree with the item 'Ideas', and a new line being edited below it"
            .x(() => device.Write("Ideas").Tap("Ideas").AddHere());

        "When the user indents, types 'Draft' and is done"
            .x(() => device.Indent().Type("Draft").Done());

        "Then 'Draft' is a child of 'Ideas'"
            .x(() => device.Outline.ShouldBe("- Ideas\n  - Draft"));
    }

    [Scenario]
    public void D_2_Indenting_the_first_item_of_its_level_changes_nothing()
    {
        var device = new Device();

        "Given the items 'Ideas' and 'Reading', with 'Ideas' being edited"
            .x(() => device.Write("Ideas", "Reading").Edit("Ideas"));

        "When the user indents"
            .x(() => device.Indent());

        "Then the tree is unchanged and 'Ideas' is still being edited"
            .x(() => device.Outline.ShouldBe("- Ideas|\n- Reading"));
    }

    [Scenario]
    public void D_76_Outdenting_places_the_item_directly_after_its_former_parent()
    {
        var device = new Device();

        "Given 'Ideas' with the children 'Draft' and 'Sketch', then 'Reading', with 'Draft' being edited"
            .x(() => device.Write("Ideas", "  Draft", "  Sketch", "Reading").Edit("Draft"));

        "When the user outdents and is done"
            .x(() => device.Outdent().Done());

        "Then 'Draft' stands at the top level between 'Ideas' and 'Reading'"
            .x(() => device.Outline.ShouldBe("- Ideas\n  - Sketch\n- Draft\n- Reading"));
    }

    [Scenario]
    public void D_76_Outdenting_an_item_at_the_top_level_changes_nothing()
    {
        var device = new Device();

        "Given the item 'Ideas' being edited"
            .x(() => device.Write("Ideas").Edit("Ideas"));

        "When the user outdents"
            .x(() => device.Outdent());

        "Then the tree is unchanged"
            .x(() => device.Outline.ShouldBe("- Ideas|"));
    }

    [Scenario]
    public void D_2_An_item_takes_its_children_along_when_it_is_indented()
    {
        var device = new Device();

        "Given 'Ideas', then 'Reading' with the child 'Books', with 'Reading' being edited"
            .x(() => device.Write("Ideas", "Reading", "  Books").Edit("Reading"));

        "When the user indents and is done"
            .x(() => device.Indent().Done());

        "Then 'Reading' and its child are inside 'Ideas'"
            .x(() => device.Outline.ShouldBe("- Ideas\n  - Reading\n    - Books"));
    }

    [Scenario]
    public void D_201_Indenting_a_line_under_a_collapsed_item_expands_that_item()
    {
        var device = new Device();

        "Given 'Ideas' with the child 'Draft', collapsed, then 'Sketch' at the top level, being edited"
            .x(() => device.Write("Ideas", "  Draft", "Sketch").TapArrowOf("Ideas").Edit("Sketch"));

        "When the user indents"
            .x(() => device.Indent());

        "Then 'Ideas' is expanded and shows 'Sketch' being edited as its last child"
            .x(() => device.Outline.ShouldBe("- Ideas\n  - Draft\n  - Sketch|"));
    }

    [Scenario]
    [Trait("ADR", "ADR-066")]
    public void D_68_The_inbox_stays_at_the_top_level_when_its_line_is_indented()
    {
        var device = new Device();

        "Given the item 'Ideas' and the inbox being edited"
            .x(() => device.Write("Ideas").Edit("Inbox"));

        "When the user indents the line and is done"
            .x(() => device.Indent().Done());

        "Then the inbox still stands last at the top level"
            .x(() => device.OutlineWithInbox.ShouldBe("- Ideas\n- Inbox"));
    }
}
