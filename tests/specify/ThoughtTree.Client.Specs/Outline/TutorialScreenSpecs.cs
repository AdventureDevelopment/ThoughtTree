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
            .x(async () => phone = await Phone.OpenAsync(browser, "en-US"))
            .Teardown(async () => await phone.CloseAsync());

        "Then the tutorial shows its welcome in English"
            .x(async () => await phone.ShouldShowItemAsync("1 👋 Welcome"));
    }

    [Scenario]
    public void D_69_D_134_A_first_start_on_a_German_device_opens_the_tutorial_in_German()
    {
        Phone phone = default!;

        "When the app starts for the first time on a phone set to German"
            .x(async () => phone = await Phone.OpenAsync(browser, "de-DE"))
            .Teardown(async () => await phone.CloseAsync());

        "Then the tutorial shows its welcome in German"
            .x(async () => await phone.ShouldShowItemAsync("1 👋 Willkommen"));
    }

    [Scenario]
    public void D_115_D_69_A_first_start_names_the_open_tree_after_the_tutorial_s_top_level_item()
    {
        Phone phone = default!;

        "When the app starts for the first time on a phone set to English"
            .x(async () => phone = await Phone.OpenAsync(browser, "en-US"))
            .Teardown(async () => await phone.CloseAsync());

        "Then the first item of the tree is 'Tutorial' and the top of the outline names the open tree 'Tutorial'"
            .x(async () =>
            {
                await phone.FirstItemShouldBeAsync("Tutorial");
                await phone.TreeNameShouldBeAsync("Tutorial");
            });
    }
}
