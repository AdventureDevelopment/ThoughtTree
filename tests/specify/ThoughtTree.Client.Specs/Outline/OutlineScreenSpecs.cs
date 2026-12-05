using LambdaTale;
using ThoughtTree.Client.Specs.Support;

namespace ThoughtTree.Client.Specs.Outline;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-041")]
[Trait("ADR", "ADR-064")]
[Collection(SharedBrowser.Name)]
public sealed class OutlineScreenSpecs(BrowserFixture browser)
{
    [Scenario]
    public void D_95_D_93_Adding_here_after_the_tutorial_opens_a_line_and_Enter_starts_the_next()
    {
        Phone phone = default!;

        "Given the app open on a phone with the tutorial"
            .x(async () => phone = await browser.OpenPhoneAsync())
            .Teardown(async () => await phone.CloseAsync());

        "When the user taps Add here, types 'Ideas', presses Enter and types 'Reading'"
            .x(async () =>
            {
                await phone.TapControlAsync("AddHere");
                await phone.TypeAsync("Ideas");
                await phone.PressAsync("Enter");
                await phone.TypeAsync("Reading");
            });

        "Then 'Ideas' is an item after the tutorial and 'Reading' is being typed below it"
            .x(async () => await phone.ShouldShowAsync(Texts.TutorialFollowedBy("- Ideas\n- Reading|")));

        "And when the user taps Done, the tree shows both items"
            .x(async () =>
            {
                await phone.TapControlAsync("Done");
                await phone.ShouldShowAsync(Texts.TutorialFollowedBy("- Ideas\n- Reading"));
                await phone.ShouldOfferAsync("AddHere");
            });
    }

    [Scenario]
    public void D_2_D_3_Tab_indents_the_line_and_Shift_Tab_outdents_it()
    {
        Phone phone = default!;

        "Given the app open on a phone with the tutorial, the item 'Ideas' and a new line typed 'Draft' below it"
            .x(async () =>
            {
                phone = await browser.OpenPhoneAsync();
                await phone.TapControlAsync("AddHere");
                await phone.TypeAsync("Ideas");
                await phone.PressAsync("Enter");
                await phone.TypeAsync("Draft");
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user presses Tab"
            .x(async () => await phone.PressAsync("Tab"));

        "Then 'Draft' is nested under 'Ideas'"
            .x(async () => await phone.ShouldShowAsync(Texts.TutorialFollowedBy("- Ideas\n  - Draft|")));

        "And when the user presses Shift+Tab, 'Draft' is back at the top level"
            .x(async () =>
            {
                await phone.PressAsync("Shift+Tab");
                await phone.ShouldShowAsync(Texts.TutorialFollowedBy("- Ideas\n- Draft|"));
            });
    }

    [Scenario]
    public void D_91_D_94_A_second_tap_opens_the_title_and_Escape_brings_back_the_previous_title()
    {
        Phone phone = default!;

        "Given the app open on a phone with the tutorial and the items 'Ideas' and 'Reading'"
            .x(async () =>
            {
                phone = await browser.OpenPhoneAsync();
                await phone.TapControlAsync("AddHere");
                await phone.TypeAsync("Ideas");
                await phone.PressAsync("Enter");
                await phone.TypeAsync("Reading");
                await phone.TapControlAsync("Done");
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user taps 'Ideas' twice and types ' and plans'"
            .x(async () =>
            {
                await phone.TapAsync("Ideas");
                await phone.TapAsync("Ideas");
                await phone.TypeAsync(" and plans");
            });

        "Then the title of 'Ideas' is being edited"
            .x(async () => await phone.ShouldShowAsync(Texts.TutorialFollowedBy("- Ideas and plans|\n- Reading")));

        "And when the user presses Escape, the item is called 'Ideas' again"
            .x(async () =>
            {
                await phone.PressAsync("Escape");
                await phone.ShouldShowAsync(Texts.TutorialFollowedBy("- Ideas\n- Reading"));
            });
    }

    [Scenario]
    public void D_54_D_75_The_editing_toolbar_indents_and_moves_the_line()
    {
        Phone phone = default!;

        "Given the app open on a phone with the tutorial and the items 'Ideas', 'Reading' and 'Travel', with 'Travel' being typed"
            .x(async () =>
            {
                phone = await browser.OpenPhoneAsync();
                await phone.TapControlAsync("AddHere");
                await phone.TypeAsync("Ideas");
                await phone.PressAsync("Enter");
                await phone.TypeAsync("Reading");
                await phone.PressAsync("Enter");
                await phone.TypeAsync("Travel");
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user taps Move up and then Indent"
            .x(async () =>
            {
                await phone.TapControlAsync("MoveUp");
                await phone.TapControlAsync("Indent");
            });

        "Then 'Travel' is nested under 'Ideas' and still being typed"
            .x(async () => await phone.ShouldShowAsync(Texts.TutorialFollowedBy("- Ideas\n  - Travel|\n- Reading")));

        "And when the user taps Outdent and Move down, 'Travel' is last again"
            .x(async () =>
            {
                await phone.TapControlAsync("Outdent");
                await phone.TapControlAsync("MoveDown");
                await phone.ShouldShowAsync(Texts.TutorialFollowedBy("- Ideas\n- Reading\n- Travel|"));
            });
    }
}
