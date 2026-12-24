using LambdaTale;
using ThoughtTree.Client.App.Specs.Support;

namespace ThoughtTree.Client.App.Specs.Outline;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-009")]
[Trait("ADR", "ADR-041")]
[Trait("ADR", "ADR-064")]
public sealed class TutorialSpecs
{
    [Scenario]
    public void D_69_A_first_start_shows_the_tutorial_tree_with_its_items_nested()
    {
        Device device = default!;

        "When the app starts for the first time with a tutorial of the lessons 'Welcome' and 'Ready', each with one line"
            .x(() => device = Device.FirstStart("Welcome", "  Tap a line to select it", "Ready", "  Write your own thoughts"));

        "Then the outline shows the tutorial's items, nested as in the tutorial"
            .x(() => device.Outline.ShouldBe("- Welcome\n  - Tap a line to select it\n- Ready\n  - Write your own thoughts"));
    }

    [Scenario]
    public void D_197_A_note_line_of_the_tutorial_is_not_an_item()
    {
        Device device = default!;

        "When the app starts for the first time with a tutorial whose line 'Try it' has a note of two lines"
            .x(() => device = Device.FirstStart("Welcome", "  Try it", "  > First line", "  > Second line"));

        "Then the outline shows only the items"
            .x(() => device.Outline.ShouldBe("- Welcome\n  - Try it"));
    }

    [Scenario]
    public void D_69_A_tutorial_in_ThoughtTree_s_own_document_starts_with_its_items_and_notes()
    {
        Device device = default!;

        "When the app starts for the first time with a document of ThoughtTree as its tutorial, deeper than six levels"
            .x(() => device = Device.FirstStartWith("---\nthoughttree-document: 1\n---\n\n# 1\n\n## 2\n\n### 3\n\n#### 4\n\n##### 5\n\n###### 6\n\n<!-- thoughts -->\n\n- 7\n\n  Its note\n"));

        "Then the outline shows every level"
            .x(() => device.Outline.ShouldBe("- 1\n  - 2\n    - 3\n      - 4\n        - 5\n          - 6\n            - 7"));

        "And the deepest item has its note"
            .x(() => device.NoteTextUnder("7").ShouldBe("Its note"));
    }

    [Scenario]
    [InlineData("")]
    [InlineData("# Tutorial\n")]
    [InlineData("---\nthoughttree-document: 1\n---\n")]
    [InlineData("---\nthoughttree-document: 2\n---\n\n# Tutorial\n")]
    [InlineData("---\nthoughttree-document: 1\n---\n\nA lost line\n\n# Tutorial\n")]
    [InlineData("---\nthoughttree-document: 1\nlesson: 1\n---\n\n# Tutorial\n")]
    public void D_69_A_tutorial_that_is_no_whole_document_of_ThoughtTree_fails_to_load(string document)
    {
        Exception? failure = null;

        "When the app starts for the first time with an empty, foreign, newer or partly readable tutorial"
            .x(() => failure = Record.Exception(() => Device.FirstStartWith(document)));

        "Then the start fails instead of showing an empty or half tutorial"
            .x(() => failure.ShouldBeOfType<FormatException>());
    }

    [Scenario]
    public void D_42_D_197_A_tutorial_item_with_a_note_shows_the_note_s_first_line_under_it()
    {
        Device device = default!;

        "When the app starts for the first time with a tutorial whose line 'Try it' has a note of two lines"
            .x(() => device = Device.FirstStart("Notes and Focus", "  Try it", "  > This is the note of this thought.", "  > Write on here, or tap ← to go back."));

        "Then 'Try it' shows the first line of its note under it, ending in an ellipsis"
            .x(() => device.NoteTextUnder("Try it").ShouldBe("This is the note of this thought. …"));
    }

    [Scenario]
    public void D_69_The_tutorial_items_are_ordinary_items_the_user_can_rename()
    {
        Device device = default!;

        "Given a first start with the tutorial lesson 'Welcome'"
            .x(() => device = Device.FirstStart("Welcome"));

        "When the user opens 'Welcome' for editing, types 'Hello' and is done"
            .x(() => device.Edit("Welcome").Type("Hello").Done());

        "Then the item is called 'Hello'"
            .x(() => device.Outline.ShouldBe("- Hello"));
    }

    [Scenario]
    public void D_95_Adding_here_after_a_first_start_puts_the_new_item_after_the_tutorial()
    {
        Device device = default!;

        "Given a first start with the tutorial lessons 'Welcome' and 'Ready'"
            .x(() => device = Device.FirstStart("Welcome", "Ready"));

        "When the user adds here, types 'Travel' and is done"
            .x(() => device.AddHere().Type("Travel").Done());

        "Then 'Travel' is the last item of the tree"
            .x(() => device.Outline.ShouldBe("- Welcome\n- Ready\n- Travel"));
    }

    [Scenario]
    public void D_115_The_name_at_the_top_is_the_title_of_the_tutorial_s_top_level_item()
    {
        Device device = default!;

        "When the app starts for the first time with a tutorial whose top-level item 'Tutorial' holds the lesson 'Welcome'"
            .x(() => device = Device.FirstStart("Tutorial", "  Welcome"));

        "Then the name at the top is 'Tutorial'"
            .x(() => device.TreeName.ShouldBe("Tutorial"));
    }

    [Scenario]
    public void D_115_Renaming_the_first_top_level_item_renames_the_tree_at_the_top()
    {
        Device device = default!;

        "Given a first start with the tutorial's top-level item 'Tutorial'"
            .x(() => device = Device.FirstStart("Tutorial", "  Welcome"));

        "When the user opens 'Tutorial' for editing, types 'Learning' and is done"
            .x(() => device.Edit("Tutorial").Type("Learning").Done());

        "Then the name at the top is 'Learning'"
            .x(() => device.TreeName.ShouldBe("Learning"));
    }
}
