using LambdaTale;
using ThoughtTree.Client.Trial.Specs.Support;

namespace ThoughtTree.Client.Trial.Specs.Parts;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-064")]
[Collection(SharedTrialBrowser.Name)]
public sealed class PageWithAndWithoutPartsSpecs(TrialBrowser browser)
{
    private readonly TrialBrowser browser = browser;

    private TrialPhone phone = default!;

    [Scenario]
    public void D_205_Copying_the_log_says_so_on_the_button()
    {
        "Given the page with a browser that allows the clipboard"
            .x(async () => this.phone = await this.browser.OpenAsync(new(this.browser.Phone()) { Permissions = ["clipboard-read", "clipboard-write"] }));

        "And the user tapped 'Paper'"
            .x(async () => await this.phone.TapAsync("Paper"));

        "When the user copies the log"
            .x(async () => await this.phone.TapButtonAsync("Copy log"));

        "Then the button reads 'Copied'"
            .x(async () => await this.phone.ShouldShowButtonAsync("Copied"));

        "And the clipboard holds a line of the log"
            .x(async () => await this.phone.ShouldHoldInTheClipboardAsync(" user core item-selected"));
    }

    [Scenario]
    public void D_205_The_buttons_of_the_log_speak_German()
    {
        "When the page opens in German"
            .x(async () => this.phone = await this.browser.OpenAsync(new(this.browser.Phone()) { Locale = "de" }));

        "Then the button reads 'Protokoll kopieren'"
            .x(async () => await this.phone.ShouldShowButtonAsync("Protokoll kopieren"));
    }

    [Scenario]
    public void The_page_works_without_the_log()
    {
        "Given the page without the log"
            .x(async () => this.phone = await this.browser.OpenAsync(fragment: "#without-log"));

        "When the user writes a line below 'Paper'"
            .x(async () =>
            {
                await this.phone.OpenTitleAsync("Paper");
                await this.phone.TypeAsync("\nPencil");
            });

        "Then the line is there"
            .x(async () => await this.phone.ShouldWriteAsync("Pencil"));

        "And no button of the log"
            .x(async () => await this.phone.ShouldShowNoButtonAsync());

        "And the page reported no error"
            .x(() => this.phone.Errors.ShouldBeEmpty());
    }

    [Scenario]
    public void The_page_opens_without_the_outline()
    {
        "When the page opens without the outline"
            .x(async () => this.phone = await this.browser.OpenAsync(fragment: "#without-outline"));

        "Then the buttons of the log are there"
            .x(async () => await this.phone.ShouldShowButtonAsync("Copy log"));

        "And the page reported no error"
            .x(() => this.phone.Errors.ShouldBeEmpty());
    }

    [Scenario]
    public void A_sheet_takes_the_keyboard_and_Escape_closes_it()
    {
        "Given the page"
            .x(async () => this.phone = await this.browser.OpenAsync());

        "When a sheet arrives"
            .x(async () => await this.phone.ArriveAsync("ArriveSheet"));

        "Then it shows and has the keyboard"
            .x(async () => await this.phone.ShouldShowSheetWithTheKeyboardAsync());

        "When the user presses Escape"
            .x(async () => await this.phone.PressAsync("Escape"));

        "Then the sheet is gone"
            .x(async () => await this.phone.ShouldShowNoSheetAsync());
    }
}
