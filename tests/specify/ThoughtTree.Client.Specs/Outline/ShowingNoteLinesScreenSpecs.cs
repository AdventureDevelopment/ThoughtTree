using LambdaTale;
using ThoughtTree.Client.Outline;
using ThoughtTree.Client.Specs.Support;

namespace ThoughtTree.Client.Specs.Outline;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-064")]
[Collection(SharedBrowser.Name)]
public sealed class ShowingNoteLinesScreenSpecs(BrowserFixture browser)
{
    [Scenario]
    public void D_42_A_link_under_a_row_shows_its_text_without_being_a_link()
    {
        Phone phone = default!;

        "Given the app open on a phone with Focus on 'Ideas' and the note 'Slides: [the talk](https://example.org/talk), **day two**'"
            .x(async () =>
            {
                phone = await Phone.OpenAsync(browser);
                await phone.WriteAsync("Ideas");
                await phone.Focus.FocusOnAsync("Ideas");
                await phone.TypeAsync("Slides: [the talk](https://example.org/talk), **day two**");
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user taps ← Back"
            .x(async () => await phone.TapControlAsync(OutlineTexts.Back));

        "Then the line under 'Ideas' shows the link's text in the link style, with no link to follow"
            .x(async () => await phone.Rows.ShouldShowTheLinkAsItsTextUnderAsync("Ideas", "the talk"));

        "And the bold words formatted"
            .x(async () => await phone.Rows.ShouldShowNoteWithElementsUnderAsync("Ideas", "p", "span", "strong"));
    }
}
