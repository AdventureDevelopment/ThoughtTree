using LambdaTale;
using ThoughtTree.Client.Outline;
using ThoughtTree.Client.Specs.Support;

namespace ThoughtTree.Client.Specs.Focus;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-045")]
[Trait("ADR", "ADR-064")]
[Collection(SharedBrowser.Name)]
public sealed class NoteEditorStylesScreenSpecs(BrowserFixture browser)
{

    [Scenario]
    public void The_editor_brings_no_styles_of_its_own_into_the_page_and_the_static_sheet_holds_all_it_needs()
    {
        Phone phone = default!;

        "Given the app open on a phone that records every violation of the content security policy"
            .x(async () =>
            {
                phone = await Phone.OpenAsync(browser);
                await phone.Styles.RecordPolicyViolationsAsync();
                await phone.WriteAsync("Ideas");
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user writes a formatted note with a table and a picture in Focus"
            .x(async () =>
            {
                await phone.Focus.FocusOnAsync("Ideas");
                await phone.PasteAsync("**bold** `code` ![chart](https://example.org/c.png)\n\n| a | b |\n| --- | --- |\n| 1 | 2 |");
            });

        "Then no policy violation occurred, the page holds no style element or adopted sheet, and the static sheet has every rule the editor asked for"
            .x(async () => await phone.Styles.ShouldHaveOnlyTheStaticStylesAsync());
    }
}
