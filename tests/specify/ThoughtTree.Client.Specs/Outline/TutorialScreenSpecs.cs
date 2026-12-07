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
    public void D_145_D_199_The_Ready_lesson_says_that_the_first_line_names_the_tree()
    {
        Phone phone = default!;

        "When the app starts for the first time on a phone set to English"
            .x(async () => phone = await Phone.OpenAsync(browser, Locales.English))
            .Teardown(async () => await phone.CloseAsync());

        "Then the lesson 'Ready?' says how the first line names the tree"
            .x(async () => await phone.ShouldShowItemAsync("The name at the top comes from the first line: rename \"Tutorial\" or put your own thought first to name your tree"));
    }

    [Scenario]
    public void D_197_D_91_The_Welcome_says_that_Enter_opens_the_selected_line_for_editing_on_a_keyboard()
    {
        Phone phone = default!;

        "When the app starts for the first time on a phone set to English"
            .x(async () => phone = await Phone.OpenAsync(browser, Locales.English))
            .Teardown(async () => await phone.CloseAsync());

        "Then the Welcome says that Enter on a keyboard opens the selected line for editing"
            .x(async () => await phone.ShouldShowItemAsync("With the keyboard, Enter opens the selected line for editing"));
    }

    [Scenario]
    public void D_197_D_91_The_Welcome_on_a_German_phone_says_that_Enter_opens_the_selected_line_for_editing_on_a_keyboard()
    {
        Phone phone = default!;

        "When the app starts for the first time on a phone set to German"
            .x(async () => phone = await Phone.OpenAsync(browser, Locales.German))
            .Teardown(async () => await phone.CloseAsync());

        "Then the Welcome says that Enter on a keyboard opens the selected line for editing"
            .x(async () => await phone.ShouldShowItemAsync("Mit der Tastatur öffnet Enter die ausgewählte Zeile zum Bearbeiten"));
    }

    [Scenario]
    public void D_197_D_201_The_lesson_Shape_thoughts_while_writing_says_that_left_collapses_an_expanded_line()
    {
        Phone phone = default!;

        "When the app starts for the first time on a phone set to English"
            .x(async () => phone = await Phone.OpenAsync(browser, Locales.English))
            .Teardown(async () => await phone.CloseAsync());

        "Then the lesson 'Shape thoughts while writing' says that the left arrow collapses an expanded line"
            .x(async () => await phone.ShouldShowItemAsync("With the keyboard, ← collapses an expanded line and → expands it"));
    }

    [Scenario]
    public void D_197_D_201_The_lesson_Shape_thoughts_while_writing_says_that_tapping_the_arrow_expands_and_collapses_a_line()
    {
        Phone phone = default!;

        "When the app starts for the first time on a phone set to German"
            .x(async () => phone = await Phone.OpenAsync(browser, Locales.German))
            .Teardown(async () => await phone.CloseAsync());

        "Then the lesson 'Shape thoughts while writing' says that tapping the arrow expands and collapses a line"
            .x(async () => await phone.ShouldShowItemAsync("Tippe auf ▶︎, um eine Zeile aufzuklappen, und auf ▽︎, um sie zuzuklappen"));
    }
}
