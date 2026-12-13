using LambdaTale;
using ThoughtTree.Client.Specs.Support;

namespace ThoughtTree.Client.Specs.Outline;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-064")]
[Trait("ADR", "ADR-096")]
[Collection(SharedBrowser.Name)]
public sealed class FirstStartScreenSpecs(BrowserFixture browser)
{
    private const string BaseFont = "Inter";

    [Scenario]
    public void D_37_A_first_start_shows_every_text_in_the_app_s_own_font()
    {
        Phone phone = default!;

        "When the app starts for the first time on a phone"
            .x(async () => phone = await Phone.OpenAsync(browser, Locales.English))
            .Teardown(async () => await phone.CloseAsync());

        "Then every text on the screen is set in Inter"
            .x(async () => await phone.Fonts.ShouldShowEveryTextInAsync(BaseFont));
    }

    [Scenario]
    public void D_37_The_app_loads_its_font_only_from_its_own_site()
    {
        Phone phone = default!;

        "When the app starts for the first time on a phone"
            .x(async () => phone = await Phone.OpenAsync(browser, Locales.English))
            .Teardown(async () => await phone.CloseAsync());

        "Then every font file comes from the app's own site"
            .x(async () => await phone.Fonts.ShouldLoadFontsOnlyFromItsOwnSiteAsync());
    }
}
