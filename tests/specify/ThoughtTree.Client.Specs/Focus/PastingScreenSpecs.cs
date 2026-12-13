using LambdaTale;
using ThoughtTree.Client.Outline;
using ThoughtTree.Client.Specs.Support;

namespace ThoughtTree.Client.Specs.Focus;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-064")]
[Trait("ADR", "ADR-072")]
[Collection(SharedBrowser.Name)]
public sealed class PastingScreenSpecs(BrowserFixture browser)
{
    [Scenario]
    public void D_155_D_163_Pasting_text_with_headings_asks_and_Turn_headings_into_thoughts_adds_them_inside()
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

        "When the user pastes text with two headings into the note"
            .x(async () => await phone.PasteAsync("Why it matters.\n# Where it sticks\nRight after reading.\n# What Mira said"));

        "Then the page asks what to do with the headings"
            .x(async () => await phone.Focus.ShouldAskAboutHeadingsAsync());

        "When the user taps Turn headings into thoughts"
            .x(async () => await phone.TapControlAsync(OutlineTexts.TurnHeadingsIntoThoughts));

        "Then the note keeps the text before the first heading and both headings are items inside"
            .x(async () =>
            {
                await phone.Focus.ShouldWriteTheNoteAsync("Why it matters.");
                await phone.ShouldShowAsync("- Where it sticks\n- What Mira said");
            });
    }
}
