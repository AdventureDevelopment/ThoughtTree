using LambdaTale;
using ThoughtTree.Client.Specs.Support;

namespace ThoughtTree.Client.Specs.Outline;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-009")]
[Trait("ADR", "ADR-032")]
[Trait("ADR", "ADR-064")]
[Collection(SharedBrowser.Name)]
public sealed class TutorialScreenSpecs(BrowserFixture browser)
{
    [Scenario]
    public void D_69_D_134_A_first_start_on_an_English_device_opens_the_tutorial_in_English()
    {
        Phone phone = default!;

        "When the app starts for the first time on a phone set to English"
            .x(async () => phone = await Phone.OpenAsync(browser, Locales.English))
            .Teardown(async () => await phone.CloseAsync());

        "Then the tutorial shows its welcome in English"
            .x(async () => await phone.ShouldShowItemAsync("1 👋 Welcome"));
    }

    [Scenario]
    public void D_69_D_134_A_first_start_on_a_German_device_opens_the_tutorial_in_German()
    {
        Phone phone = default!;

        "When the app starts for the first time on a phone set to German"
            .x(async () => phone = await Phone.OpenAsync(browser, Locales.German))
            .Teardown(async () => await phone.CloseAsync());

        "Then the tutorial shows its welcome in German"
            .x(async () => await phone.ShouldShowItemAsync("1 👋 Willkommen"));
    }

    [Scenario]
    public void D_115_D_69_A_first_start_names_the_open_tree_after_the_tutorial_s_top_level_item()
    {
        Phone phone = default!;

        "When the app starts for the first time on a phone set to English"
            .x(async () => phone = await Phone.OpenAsync(browser, Locales.English))
            .Teardown(async () => await phone.CloseAsync());

        "Then the first item of the tree is 'Tutorial' and the top of the outline names the open tree 'Tutorial'"
            .x(async () =>
            {
                await phone.ShouldShowFirstItemAsync("Tutorial");
                await phone.ShouldNameTheTreeAsync("Tutorial");
            });
    }

    [Scenario]
    public void D_145_D_199_The_Ready_lesson_says_that_the_first_thought_names_the_tree()
    {
        Phone phone = default!;

        "When the app starts for the first time on a phone set to English"
            .x(async () => phone = await Phone.OpenAsync(browser, Locales.English))
            .Teardown(async () => await phone.CloseAsync());

        "Then the lesson 'Ready?' says how the first thought names the tree"
            .x(async () => await phone.ShouldShowItemAsync("The name at the top comes from the first thought"));
    }

    [Scenario]
    public void D_197_D_91_The_Welcome_says_that_Enter_opens_the_selected_thought_on_a_keyboard()
    {
        Phone phone = default!;

        "When the app starts for the first time on a phone set to English"
            .x(async () => phone = await Phone.OpenAsync(browser, Locales.English))
            .Teardown(async () => await phone.CloseAsync());

        "Then the Welcome says that Enter on a keyboard opens the selected thought"
            .x(async () => await phone.ShouldShowItemAsync("↵ Enter opens the selected thought"));
    }

    [Scenario]
    public void D_197_D_91_The_Welcome_on_a_German_phone_says_that_Enter_opens_the_selected_thought_on_a_keyboard()
    {
        Phone phone = default!;

        "When the app starts for the first time on a phone set to German"
            .x(async () => phone = await Phone.OpenAsync(browser, Locales.German))
            .Teardown(async () => await phone.CloseAsync());

        "Then the Welcome says that Enter on a keyboard opens the selected thought"
            .x(async () => await phone.ShouldShowItemAsync("↵ Enter öffnet den ausgewählten Gedanken"));
    }

    [Scenario]
    public void D_197_D_201_The_lesson_Shape_thoughts_while_writing_says_that_left_collapses_and_right_expands_a_thought()
    {
        Phone phone = default!;

        "When the app starts for the first time on a phone set to English"
            .x(async () => phone = await Phone.OpenAsync(browser, Locales.English))
            .Teardown(async () => await phone.CloseAsync());

        "Then the lesson 'Shape thoughts while writing' says that the left arrow collapses an expanded thought"
            .x(async () => await phone.ShouldShowItemAsync("← collapses an expanded thought"));

        "And it says that the right arrow expands a collapsed thought"
            .x(async () => await phone.ShouldShowItemAsync("→ expands a collapsed one"));
    }

    [Scenario]
    public void D_197_D_201_The_lesson_Shape_thoughts_while_writing_on_a_German_phone_says_that_tapping_the_arrows_expands_and_collapses_a_thought()
    {
        Phone phone = default!;

        "When the app starts for the first time on a phone set to German"
            .x(async () => phone = await Phone.OpenAsync(browser, Locales.German))
            .Teardown(async () => await phone.CloseAsync());

        "Then the lesson 'Shape thoughts while writing' says that tapping the closed arrow expands a thought"
            .x(async () => await phone.ShouldShowItemAsync("Tippe auf ▶︎, um einen Gedanken aufzuklappen"));

        "And it says that tapping the open arrow collapses it again"
            .x(async () => await phone.ShouldShowItemAsync("Tippe auf ▽︎, um ihn wieder zuzuklappen"));
    }

    [Scenario]
    public void D_197_The_lesson_Shape_thoughts_while_writing_teaches_deepening_a_thought_in_a_section_of_its_own()
    {
        Phone phone = default!;

        "When the app starts for the first time on a phone set to English"
            .x(async () => phone = await Phone.OpenAsync(browser, Locales.English))
            .Teardown(async () => await phone.CloseAsync());

        "Then the lesson 'Shape thoughts while writing' holds the section 'Deepening a thought' with the line on the space key"
            .x(async () => await phone.ShouldShowUnderAsync("Deepening a thought", "Start a new thought with a ␣ space"));
    }

    [Scenario]
    public void D_197_D_202_The_lesson_Shape_thoughts_while_writing_teaches_Focus_in_the_section_Notes_and_Focus()
    {
        Phone phone = default!;

        "When the app starts for the first time on a phone set to English"
            .x(async () => phone = await Phone.OpenAsync(browser, Locales.English))
            .Teardown(async () => await phone.CloseAsync());

        "Then the lesson 'Shape thoughts while writing' holds the section '📄 Notes and Focus' with the line on Focus"
            .x(async () => await phone.ShouldShowUnderAsync("📄 Notes and Focus", "⋯ › Focus shows a thought with its whole note"));
    }

    [Scenario]
    public void D_197_D_203_The_lesson_Capture_first_structure_later_follows_the_Welcome_and_teaches_the_capture_button()
    {
        Phone phone = default!;

        "When the app starts for the first time on a phone set to English"
            .x(async () => phone = await Phone.OpenAsync(browser, Locales.English))
            .Teardown(async () => await phone.CloseAsync());

        "Then the lesson 'Capture first, structure later' holds the line on the capture button"
            .x(async () => await phone.ShouldShowUnderAsync("2 📥 Capture first, structure later", "📥 catches it wherever you are"));
    }

    [Scenario]
    public void D_197_D_203_The_lesson_Capture_first_structure_later_on_a_German_phone_teaches_the_inbox()
    {
        Phone phone = default!;

        "When the app starts for the first time on a phone set to German"
            .x(async () => phone = await Phone.OpenAsync(browser, Locales.German))
            .Teardown(async () => await phone.CloseAsync());

        "Then the lesson 'Erst festhalten, später strukturieren' holds the line on the inbox"
            .x(async () => await phone.ShouldShowUnderAsync("2 📥 Erst festhalten, später strukturieren", "Der Eingang bewahrt ihn ohne Druck"));
    }

    [Scenario]
    public void D_203_The_inbox_is_titled_with_the_capture_sign_in_English()
    {
        Phone phone = default!;

        "When the app starts for the first time on a phone"
            .x(async () => phone = await Phone.OpenAsync(browser))
            .Teardown(async () => await phone.CloseAsync());

        "Then the last line of the tree is '📥 Inbox'"
            .x(async () => await phone.ShouldShowLastAsync("📥 Inbox"));
    }

    [Scenario]
    public void D_203_The_inbox_is_titled_with_the_capture_sign_in_German()
    {
        Phone phone = default!;

        "When the app starts for the first time on a phone set to German"
            .x(async () => phone = await Phone.OpenAsync(browser, Locales.German))
            .Teardown(async () => await phone.CloseAsync());

        "Then the last line of the tree is '📥 Eingang'"
            .x(async () => await phone.ShouldShowLastAsync("📥 Eingang"));
    }

    [Scenario]
    public void D_197_Every_title_of_the_tutorial_fits_on_two_lines_of_a_narrow_phone_in_English()
    {
        Phone phone = default!;

        "When the app starts for the first time on a narrow phone set to English"
            .x(async () => phone = await Phone.OpenNarrowAsync(browser, Locales.English))
            .Teardown(async () => await phone.CloseAsync());

        "Then every title of the tutorial shows in full, on at most two lines"
            .x(async () => await phone.ShouldShowEveryTitleInFullAsync());
    }

    [Scenario]
    public void D_197_Every_title_of_the_tutorial_fits_on_two_lines_of_a_narrow_phone_in_German()
    {
        Phone phone = default!;

        "When the app starts for the first time on a narrow phone set to German"
            .x(async () => phone = await Phone.OpenNarrowAsync(browser, Locales.German))
            .Teardown(async () => await phone.CloseAsync());

        "Then every title of the tutorial shows in full, on at most two lines"
            .x(async () => await phone.ShouldShowEveryTitleInFullAsync());
    }

    [Scenario]
    public void D_197_D_42_Lesson_3_says_that_a_note_shows_its_first_line_under_the_thought()
    {
        Phone phone = default!;

        "When the app starts for the first time on a phone set to English"
            .x(async () => phone = await Phone.OpenAsync(browser, Locales.English))
            .Teardown(async () => await phone.CloseAsync());

        "Then lesson 3 says that a note shows its first line under the thought"
            .x(async () => await phone.ShouldShowItemAsync("A note shows its first line under the thought"));
    }

    [Scenario]
    public void D_42_D_197_The_try_it_thought_of_lesson_3_shows_the_first_line_of_its_note_under_it()
    {
        Phone phone = default!;

        "When the app starts for the first time on a phone set to English"
            .x(async () => phone = await Phone.OpenAsync(browser, Locales.English))
            .Teardown(async () => await phone.CloseAsync());

        "Then the try-it thought of '📄 Notes and Focus' shows the first line of its note under it, ending in an ellipsis"
            .x(async () => await phone.ShouldShowNoteUnderAsync("Try it: select this thought, then ⋯ › Focus", "This is the note of this thought. …"));
    }

    [Scenario]
    public void D_197_D_42_Lesson_3_s_line_on_the_first_line_of_a_note_shows_the_first_line_of_its_own_note()
    {
        Phone phone = default!;

        "When the app starts for the first time on a phone set to English"
            .x(async () => phone = await Phone.OpenAsync(browser, Locales.English))
            .Teardown(async () => await phone.CloseAsync());

        "Then the line 'A note shows its first line under the thought' shows the first line of its own note under it, ending in an ellipsis"
            .x(async () => await phone.ShouldShowNoteUnderAsync("A note shows its first line under the thought", "Like this: the first line of this note …"));
    }

    [Scenario]
    public void D_197_D_42_Lesson_3_s_line_on_the_first_line_of_a_note_shows_the_first_line_of_its_own_note_in_German()
    {
        Phone phone = default!;

        "When the app starts for the first time on a phone set to German"
            .x(async () => phone = await Phone.OpenAsync(browser, Locales.German))
            .Teardown(async () => await phone.CloseAsync());

        "Then the line 'Eine Notiz zeigt ihre erste Zeile unter dem Gedanken' shows the first line of its own note under it, ending in an ellipsis"
            .x(async () => await phone.ShouldShowNoteUnderAsync("Eine Notiz zeigt ihre erste Zeile unter dem Gedanken", "So wie hier: die erste Zeile dieser Notiz …"));
    }

    [Scenario]
    public void D_197_D_202_Lesson_3_names_each_way_back_from_Focus_as_a_thought_under_Back_to_where_you_were()
    {
        Phone phone = default!;

        "When the app starts for the first time on a phone set to English"
            .x(async () => phone = await Phone.OpenAsync(browser, Locales.English))
            .Teardown(async () => await phone.CloseAsync());

        "Then 'Back to where you were' holds the thought on ← at the top left"
            .x(async () => await phone.ShouldShowUnderAsync("Back to where you were", "Tap ← at the top left"));

        "And it holds the thought on Esc"
            .x(async () => await phone.ShouldShowUnderAsync("Back to where you were", "Press Esc, twice while you write"));

        "And it holds the thought on the back button"
            .x(async () => await phone.ShouldShowUnderAsync("Back to where you were", "Or use the back button of your phone or browser"));
    }

    [Scenario]
    public void D_197_D_202_Lesson_3_names_each_way_back_from_Focus_as_a_thought_under_Back_to_where_you_were_in_German()
    {
        Phone phone = default!;

        "When the app starts for the first time on a phone set to German"
            .x(async () => phone = await Phone.OpenAsync(browser, Locales.German))
            .Teardown(async () => await phone.CloseAsync());

        "Then 'Zurück, wo du warst' holds the thought on ← at the top left"
            .x(async () => await phone.ShouldShowUnderAsync("Zurück, wo du warst", "Tippe oben links auf ←"));

        "And it holds the thought on Esc"
            .x(async () => await phone.ShouldShowUnderAsync("Zurück, wo du warst", "Drück Esc, beim Schreiben zweimal"));

        "And it holds the thought on the back button"
            .x(async () => await phone.ShouldShowUnderAsync("Zurück, wo du warst", "Oder nimm die Zurück-Taste von Handy oder Browser"));
    }
}
