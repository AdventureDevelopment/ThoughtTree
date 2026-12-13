using LambdaTale;
using ThoughtTree.Client.Specs.Support;

namespace ThoughtTree.Client.Specs.Focus;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-064")]
[Trait("ADR", "ADR-072")]
[Collection(SharedBrowser.Name)]
public sealed class TypingAHeadingScreenSpecs(BrowserFixture browser)
{
    [Scenario]
    public void D_155_A_heading_typed_in_the_note_and_confirmed_with_Enter_becomes_the_first_item_inside()
    {
        Phone phone = default!;

        "Given the app open on a phone with Focus on 'Ideas', its child 'Draft', and the note 'We keep what we connect.'"
            .x(async () =>
            {
                phone = await Phone.OpenAsync(browser);
                await phone.WriteAsync("Ideas", "  Draft");
                await phone.Focus.FocusOnAsync("Ideas");
                await phone.TypeAsync("We keep what we connect.");
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user types '## Where it sticks' on a new line, presses Enter and types 'More'"
            .x(async () =>
            {
                await phone.PressAsync("Enter");
                await phone.TypeAsync("## Where it sticks");
                await phone.PressAsync("Enter");
                await phone.TypeAsync("More");
            });

        "Then 'More' stands on the line where the heading was, and 'Where it sticks' stands first inside"
            .x(async () =>
            {
                await phone.Focus.ShouldWriteTheNoteAsync("We keep what we connect.\nMore");
                await phone.ShouldShowAsync("- Where it sticks\n- Draft");
            });
    }
}
