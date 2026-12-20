using LambdaTale;
using ThoughtTree.Client.Specs.Support;

namespace ThoughtTree.Client.Specs.Outline;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-064")]
[Collection(SharedBrowser.Name)]
public sealed class ShowingTitlesScreenSpecs(BrowserFixture browser)
{
    [Scenario]
    public void D_70_A_row_shows_its_title_bold_and_italic_without_markers()
    {
        Phone phone = default!;

        "Given the app open on a phone"
            .x(async () => phone = await Phone.OpenAsync(browser))
            .Teardown(async () => await phone.CloseAsync());

        "When the user writes the title 'Read **slowly**, then *write*'"
            .x(async () => await phone.WriteAsync("Read **slowly**, then *write*"));

        "Then the row 'Read slowly, then write' shows the bold and the italic words"
            .x(async () => await phone.Rows.ShouldShowTitleWithElementsAsync("Read slowly, then write", "strong", "em"));
    }
}
