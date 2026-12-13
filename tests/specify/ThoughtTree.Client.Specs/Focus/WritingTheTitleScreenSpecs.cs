using LambdaTale;
using ThoughtTree.Client.Specs.Support;

namespace ThoughtTree.Client.Specs.Focus;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-033")]
[Trait("ADR", "ADR-064")]
[Collection(SharedBrowser.Name)]
public sealed class WritingTheTitleScreenSpecs(BrowserFixture browser)
{
    [Scenario]
    public void D_77_D_202_Enter_in_the_title_saves_it_without_a_line_break_and_moves_the_focus_to_Back()
    {
        Phone phone = default!;

        "Given the app open on a phone with Focus on 'Ideas' after the tutorial"
            .x(async () =>
            {
                phone = await Phone.OpenAsync(browser);
                await phone.WriteAsync("Ideas");
                await phone.Focus.FocusOnAsync("Ideas");
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user taps the title, adds ' and plans' and presses Enter"
            .x(async () =>
            {
                await phone.Focus.TapFocusTitleAsync();
                await phone.PressAsync("End");
                await phone.TypeAsync(" and plans");
                await phone.PressAsync("Enter");
            });

        "Then the title reads 'Ideas and plans' without a line break, and ← Back has the focus"
            .x(async () =>
            {
                await phone.Focus.ShouldShowFocusOnAsync("Ideas and plans");
                await phone.Focus.ShouldHaveTheKeyboardOnBackAsync();
            });
    }
}
