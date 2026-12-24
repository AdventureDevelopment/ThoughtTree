using LambdaTale;
using ThoughtTree.Client.Specs.Support;

namespace ThoughtTree.Client.Specs.Import;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-033")]
[Trait("ADR", "ADR-080")]
[Collection(SharedBrowser.Name)]
public sealed class ClosingTheImportSheetScreenSpecs(BrowserFixture browser)
{
    [Scenario]
    [InlineData("Escape")]
    [InlineData("Back")]
    public void D_204_Escape_and_the_devices_Back_close_the_sheet_and_add_nothing(string way)
    {
        Phone phone = default!;
        PhoneImport import = default!;

        "Given the sheet of a file for 'Ideas' open on a phone"
            .x(async () =>
            {
                (phone, import) = await PhoneImport.OpenWithIdeasAsync(browser);
                await import.ChooseFileForAsync("Ideas", "product.md", ImportSamples.Product);
            })
            .Teardown(async () => await phone.CloseAsync());

        $"When the user closes it with {way}"
            .x(async () => await (way == "Back" ? phone.GoBackInTheBrowserAsync() : phone.PressAsync("Escape")));

        "Then the outline is as it was and 'Ideas' has the keyboard"
            .x(async () =>
            {
                await import.ShouldShowNoSheetAsync();
                await phone.ShouldShowAsync(Texts.TutorialFollowedBy("- Ideas\n  - Draft"));
                await phone.ShouldSelectAndFocusAsync("Ideas");
            });
    }
}
