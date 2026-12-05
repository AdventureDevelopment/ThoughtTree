using LambdaTale;
using ThoughtTree.Client.App.Specs.Support;

namespace ThoughtTree.Client.App.Specs.Outline;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-041")]
public sealed class IndentingSpecs
{
    [Scenario]
    public void D_2_Indenting_makes_the_item_the_last_child_of_the_item_above_it()
    {
        var phone = new Phone();

        "Given 'Ideas' with the child 'Draft', then 'Sketch' at the top level, being edited"
            .x(() => phone.Write("Ideas", "  Draft", "Sketch").Tap("Sketch").Tap("Sketch"));

        "When the user indents"
            .x(() => phone.Indent().Done());

        "Then 'Sketch' is the last child of 'Ideas'"
            .x(() => phone.Outline.ShouldBe("- Ideas\n  - Draft\n  - Sketch"));
    }

    [Scenario]
    public void D_2_Indenting_a_new_line_before_typing_nests_it_under_the_line_above()
    {
        var phone = new Phone();

        "Given a tree with the item 'Ideas', and a new line being edited below it"
            .x(() => phone.Write("Ideas").Tap("Ideas").AddHere());

        "When the user indents, types 'Draft' and is done"
            .x(() => phone.Indent().Type("Draft").Done());

        "Then 'Draft' is a child of 'Ideas'"
            .x(() => phone.Outline.ShouldBe("- Ideas\n  - Draft"));
    }

    [Scenario]
    public void D_2_Indenting_the_first_item_of_its_level_changes_nothing()
    {
        var phone = new Phone();

        "Given the items 'Ideas' and 'Reading', with 'Ideas' being edited"
            .x(() => phone.Write("Ideas", "Reading").Tap("Ideas").Tap("Ideas"));

        "When the user indents"
            .x(() => phone.Indent());

        "Then the tree is unchanged and 'Ideas' is still being edited"
            .x(() => phone.Outline.ShouldBe("- Ideas|\n- Reading"));
    }

    [Scenario]
    public void D_76_Outdenting_places_the_item_directly_after_its_former_parent()
    {
        var phone = new Phone();

        "Given 'Ideas' with the children 'Draft' and 'Sketch', then 'Reading', with 'Draft' being edited"
            .x(() => phone.Write("Ideas", "  Draft", "  Sketch", "Reading").Tap("Draft").Tap("Draft"));

        "When the user outdents"
            .x(() => phone.Outdent().Done());

        "Then 'Draft' stands at the top level between 'Ideas' and 'Reading'"
            .x(() => phone.Outline.ShouldBe("- Ideas\n  - Sketch\n- Draft\n- Reading"));
    }

    [Scenario]
    public void D_3_Outdenting_an_item_at_the_top_level_changes_nothing()
    {
        var phone = new Phone();

        "Given the item 'Ideas' being edited"
            .x(() => phone.Write("Ideas").Tap("Ideas").Tap("Ideas"));

        "When the user outdents"
            .x(() => phone.Outdent());

        "Then the tree is unchanged"
            .x(() => phone.Outline.ShouldBe("- Ideas|"));
    }

    [Scenario]
    public void D_2_An_item_takes_its_children_along_when_it_is_indented()
    {
        var phone = new Phone();

        "Given 'Ideas', then 'Reading' with the child 'Books', with 'Reading' being edited"
            .x(() => phone.Write("Ideas", "Reading", "  Books").Tap("Reading").Tap("Reading"));

        "When the user indents"
            .x(() => phone.Indent().Done());

        "Then 'Reading' and its child are inside 'Ideas'"
            .x(() => phone.Outline.ShouldBe("- Ideas\n  - Reading\n    - Books"));
    }

    [Scenario]
    public void D_2_A_line_stays_edited_when_the_field_at_its_old_place_loses_the_focus()
    {
        var phone = new Phone();

        "Given the item 'Ideas' and a new line typed 'Draft' below it"
            .x(() => phone.Write("Ideas").Tap("Ideas").AddHere().Type("Draft"));

        "When the user indents and the field at the line's old place loses the focus"
            .x(() => phone.IndentAndLeaveTheOldField());

        "Then 'Draft' is still being edited, nested under 'Ideas'"
            .x(() => phone.Outline.ShouldBe("- Ideas\n  - Draft|"));
    }
}
