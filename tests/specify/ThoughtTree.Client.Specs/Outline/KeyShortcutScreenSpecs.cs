using LambdaTale;
using ThoughtTree.Client.Specs.Support;

namespace ThoughtTree.Client.Specs.Outline;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-041")]
[Trait("ADR", "ADR-064")]
[Collection(SharedBrowser.Name)]
public sealed class KeyShortcutScreenSpecs(BrowserFixture browser)
{
    [Scenario]
    public void D_2_D_76_A_space_typed_first_in_a_new_line_nests_it_under_the_line_above()
    {
        Phone phone = default!;

        "Given the app open on a phone with the tutorial, the item 'Ideas' and a new line below it"
            .x(async () =>
            {
                phone = await browser.OpenPhoneAsync();
                await phone.TapControlAsync("AddHere");
                await phone.TypeAsync("Ideas");
                await phone.PressAsync("Enter");
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user types a space"
            .x(async () => await phone.TypeAsync(" "));

        "Then the empty line is nested under 'Ideas' and still being edited"
            .x(async () => await phone.ShouldShowAsync(Texts.TutorialFollowedBy("- Ideas\n  - |")));
    }

    [Scenario]
    public void D_3_D_76_Backspace_in_an_empty_nested_line_moves_it_back_out()
    {
        Phone phone = default!;

        "Given the app open on a phone with the tutorial, the item 'Ideas' and a new line nested under it"
            .x(async () =>
            {
                phone = await browser.OpenPhoneAsync();
                await phone.TapControlAsync("AddHere");
                await phone.TypeAsync("Ideas");
                await phone.PressAsync("Enter");
                await phone.TapControlAsync("Indent");
                await phone.ShouldShowAsync(Texts.TutorialFollowedBy("- Ideas\n  - |"));
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user presses Backspace"
            .x(async () => await phone.PressAsync("Backspace"));

        "Then the empty line stands after 'Ideas' at the top level and is still being edited"
            .x(async () => await phone.ShouldShowAsync(Texts.TutorialFollowedBy("- Ideas\n- |")));
    }

    [Scenario]
    public void D_3_Backspace_in_an_empty_new_line_at_the_top_level_removes_the_line()
    {
        Phone phone = default!;

        "Given the app open on a phone with the tutorial, the item 'Ideas' and a new line below it"
            .x(async () =>
            {
                phone = await browser.OpenPhoneAsync();
                await phone.TapControlAsync("AddHere");
                await phone.TypeAsync("Ideas");
                await phone.PressAsync("Enter");
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user presses Backspace"
            .x(async () => await phone.PressAsync("Backspace"));

        "Then the empty line is gone and the bottom bar offers Add here"
            .x(async () =>
            {
                await phone.ShouldShowAsync(Texts.TutorialFollowedBy("- Ideas"));
                await phone.ShouldOfferAsync("AddHere");
            });
    }
}
