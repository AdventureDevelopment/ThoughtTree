using LambdaTale;
using ThoughtTree.Client.Specs.Support;

namespace ThoughtTree.Client.Specs.Outline;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-042")]
[Collection(SharedBrowser.Name)]
public sealed class LeavingThePageScreenSpecs(BrowserFixture browser)
{
    [Scenario]
    public void D_54_Back_in_the_app_without_the_on_screen_keyboard_the_typed_title_is_saved_and_typing_ends()
    {
        Phone phone = default!;

        "Given the app open on a phone with the tutorial and the items 'Ideas' and 'Reading', with 'Ideas' being renamed to 'Ideas and plans' with the on-screen keyboard"
            .x(async () =>
            {
                phone = await Phone.OpenAsync(browser);
                await phone.WriteAsync("Ideas", "Reading");
                await phone.EditAsync("Ideas");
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

        "Then the outline shows 'Ideas and plans' no longer being typed"
            .x(async () => await phone.ShouldShowAsync(Texts.TutorialFollowedBy("- Ideas and plans\n- Reading")));
    }
}
