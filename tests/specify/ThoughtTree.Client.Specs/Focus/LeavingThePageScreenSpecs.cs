using LambdaTale;
using ThoughtTree.Client.Specs.Support;

namespace ThoughtTree.Client.Specs.Focus;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-042")]
[Collection(SharedBrowser.Name)]
public sealed class LeavingThePageScreenSpecs(BrowserFixture browser)
{
    [Scenario]
    public void D_202_Back_in_the_app_without_the_on_screen_keyboard_the_note_is_read()
    {
        Phone phone = default!;

        "Given the app open on a phone with Focus on 'Ideas' and 'First thoughts' written with the on-screen keyboard"
            .x(async () =>
            {
                phone = await Phone.OpenAsync(browser);
                await phone.WriteAsync("Ideas");
                await phone.Focus.FocusOnAsync("Ideas");
                await phone.OpenTheOnScreenKeyboardAsync();
                await phone.TypeAsync("First thoughts");
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user switches to another app and back, and the on-screen keyboard stays closed"
            .x(async () =>
            {
                await phone.SwitchToAnotherAppAsync();
                await phone.SwitchBackToTheAppAsync();
            });

        "Then the note reads 'First thoughts' and the keyboard focus is on Back"
            .x(async () =>
            {
                await phone.Focus.ShouldShowTheNoteAsync("First thoughts");
                await phone.Focus.ShouldHaveTheKeyboardOnBackAsync();
            });
    }

    [Scenario]
    public void D_202_Back_in_the_app_with_a_hardware_keyboard_the_note_is_still_written()
    {
        Phone tablet = default!;

        "Given the app open on a tablet with a hardware keyboard with Focus on 'Ideas' and 'First thoughts' written"
            .x(async () =>
            {
                tablet = await Phone.OpenTabletWithAHardwareKeyboardAsync(browser);
                await tablet.WriteAsync("Ideas");
                await tablet.Focus.FocusOnAsync("Ideas");
                await tablet.TypeAsync("First thoughts");
            })
            .Teardown(async () => await tablet.CloseAsync());

        "When the user switches to another app and back"
            .x(async () =>
            {
                await tablet.SwitchToAnotherAppAsync();
                await tablet.SwitchBackToTheAppAsync();
            });

        "Then the note 'First thoughts' is still written"
            .x(async () => await tablet.Focus.ShouldWriteTheNoteAsync("First thoughts"));
    }

    [Scenario]
    public void D_202_Back_in_the_app_without_the_on_screen_keyboard_the_Focus_title_is_saved_and_the_keyboard_focus_is_on_Back()
    {
        Phone phone = default!;

        "Given the app open on a phone with Focus on 'Ideas' and ' and plans' typed into its title with the on-screen keyboard"
            .x(async () =>
            {
                phone = await Phone.OpenAsync(browser);
                await phone.WriteAsync("Ideas");
                await phone.Focus.FocusOnAsync("Ideas");
                await phone.Focus.TapFocusTitleAsync();
                await phone.PressAsync("End");
                await phone.OpenTheOnScreenKeyboardAsync();
                await phone.TypeAsync(" and plans");
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user switches to another app and back, and the on-screen keyboard stays closed"
            .x(async () =>
            {
                await phone.SwitchToAnotherAppAsync();
                await phone.SwitchBackToTheAppAsync();
            });

        "Then Focus shows the title 'Ideas and plans' and the keyboard focus is on Back"
            .x(async () =>
            {
                await phone.Focus.ShouldShowFocusOnAsync("Ideas and plans");
                await phone.Focus.ShouldHaveTheKeyboardOnBackAsync();
            });
    }
}
