using LambdaTale;
using ThoughtTree.Client.Specs.Support;

namespace ThoughtTree.Client.Specs.Outline;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-033")]
[Trait("ADR", "ADR-064")]
[Collection(SharedBrowser.Name)]
public sealed class FormattingTheTitleScreenSpecs(BrowserFixture browser)
{
    [Scenario]
    public void D_152_Ctrl_B_in_a_row_s_title_wraps_the_selected_words_in_two_stars_and_again_removes_them()
    {
        Phone phone = default!;

        "Given the app open on a phone with 'Read slowly' being edited and 'slowly' selected"
            .x(async () =>
            {
                phone = await Phone.OpenAsync(browser);
                await phone.WriteAsync("Read slowly");
                await phone.TapAsync("Read slowly");
                await phone.PressAsync("End");
                await phone.Note.SelectBackAsync("slowly".Length);
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user presses Ctrl+B"
            .x(async () => await phone.PressAsync("ControlOrMeta+b"));

        "Then the title field holds 'Read **slowly**'"
            .x(async () => await phone.ShouldFocusTitleFieldAsync("Read **slowly**"));

        "When the user presses Ctrl+B again"
            .x(async () => await phone.PressAsync("ControlOrMeta+b"));

        "Then the title field holds 'Read slowly' again"
            .x(async () => await phone.ShouldFocusTitleFieldAsync("Read slowly"));
    }

    [Scenario]
    public void D_152_Ctrl_I_in_the_Focus_title_wraps_the_selected_words_in_one_star()
    {
        Phone phone = default!;

        "Given the app open on a phone with Focus on 'Read slowly' and 'slowly' selected in its title"
            .x(async () =>
            {
                phone = await Phone.OpenAsync(browser);
                await phone.WriteAsync("Read slowly");
                await phone.Focus.FocusOnAsync("Read slowly");
                await phone.Focus.TapFocusTitleAsync();
                await phone.PressAsync("End");
                await phone.Note.SelectBackAsync("slowly".Length);
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user presses Ctrl+I"
            .x(async () => await phone.PressAsync("ControlOrMeta+i"));

        "Then the title field holds 'Read *slowly*'"
            .x(async () => await phone.ShouldFocusTitleFieldAsync("Read *slowly*"));
    }
}
