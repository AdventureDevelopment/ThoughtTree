using Microsoft.Playwright;
using ThoughtTree.Client.Export;
using ThoughtTree.Client.Outline;

namespace ThoughtTree.Client.Specs.Support;

public sealed class PhoneExport
{
    private readonly Phone phone;
    private readonly PageCore core;
    private readonly PhoneSheet sheet;
    private IDownload? download;

    public PhoneExport(Phone phone)
    {
        this.phone = phone;
        this.core = phone.Core;
        this.sheet = new PhoneSheet(phone, ExportTestIds.Sheet);
    }

    public async Task OpenExportOfAsync(string title)
    {
        await this.sheet.OpenTheItemMenuOfAsync(title);
        await this.core.TapThenWaitForNextFrameAsync(this.MenuEntry());
        await this.ShouldShowTheSheetWithTheKeyboardAsync();
    }

    public async Task ChooseOpmlAsync() => await this.sheet.TapAsync(this.sheet.Content.GetByRole(AriaRole.Radio).Last);

    public async Task TickTheWarningAsync() => await this.sheet.TapAsync(this.sheet.Content.GetByRole(AriaRole.Checkbox));

    public async Task AskWhatThisMeansAsync() => await this.sheet.TapAsync(this.Button(ExportTexts.WhatThisMeans));

    public async Task TapExportAsync() => await this.sheet.TapAsync(this.Button(ExportTexts.ExportUnencrypted));

    public Task TapCloseAsync() => this.sheet.TapCloseAsync();

    public async Task ExportAsync() => await this.SaveWhileAsync(this.TapExportAsync);

    public async Task SaveWhileAsync(Func<Task> action) => this.download = await this.core.Page.RunAndWaitForDownloadAsync(action);

    public async Task ExportInABrowserThatRefusesAsync()
    {
        await this.core.LetTheBrowserRefuseAsync(OutlinePageScripts.RefuseToSaveFiles);
        await this.TapExportAsync();
    }

    public async Task ExportForTheFirstTimeAsync(string title)
    {
        await this.OpenExportOfAsync(title);
        await this.TickTheWarningAsync();
        await this.ExportAsync();
    }

    public async Task ShouldHaveSavedAsync(string name, string text)
    {
        var saved = this.download.ShouldNotBeNull("No file was downloaded.");
        saved.SuggestedFilename.ShouldBe(name);
        (await File.ReadAllTextAsync(await saved.PathAsync())).ShouldBe(text);
    }

    public async Task MoveTheKeyboardToExportAsync()
    {
        await this.Button(ExportTexts.ExportUnencrypted).FocusAsync();
        await this.ShouldHaveTheKeyboardOnExportAsync();
    }

    public Task ShouldHaveTheKeyboardOnCloseAsync() => this.sheet.ShouldHaveTheKeyboardOnCloseAsync();

    public async Task MoveToItWithTheArrowKeysAsync()
    {
        var entries = await this.core.Page.GetByTestId(TestIds.ItemMenu).GetByRole(AriaRole.Menuitem).CountAsync();
        for (var moved = 0; moved < entries && !await this.MenuEntry().EvaluateAsync<bool>("entry => entry === document.activeElement"); moved++)
        {
            await this.phone.PressAsync("ArrowDown");
        }
    }

    public async Task ShouldHaveTheKeyboardInTheMenuAsync() => await Assertions.Expect(this.MenuEntry()).ToBeFocusedAsync();

    public async Task ShouldHaveTheKeyboardOnExportAsync() => await Assertions.Expect(this.Button(ExportTexts.ExportUnencrypted)).ToBeFocusedAsync();

    public Task ShouldShowTheSheetWithTheKeyboardAsync() => this.sheet.ShouldHaveTheKeyboardAsync();

    public async Task ShouldNameTheItemAndItsCountAsync(string title, int items) =>
        await Assertions.Expect(this.sheet.Content).ToHaveAccessibleNameAsync(Texts.OfExport(this.core.Language, ExportTexts.TitleKeyOf(new(items)), title, items));

    public async Task ShouldAskForATickAsync()
    {
        await Assertions.Expect(this.sheet.Content.GetByRole(AriaRole.Checkbox)).Not.ToBeCheckedAsync();
        await Assertions.Expect(this.Button(ExportTexts.ExportUnencrypted)).ToBeDisabledAsync();
    }

    public async Task ShouldShowTheBriefWarningAsync()
    {
        await Assertions.Expect(this.Button(ExportTexts.WhatThisMeans)).ToBeVisibleAsync();
        await Assertions.Expect(this.FullWarning()).ToHaveCountAsync(0);
        await Assertions.Expect(this.sheet.Content.GetByRole(AriaRole.Checkbox)).ToHaveCountAsync(0);
    }

    public async Task ShouldShowTheFullWarningAsync() => await Assertions.Expect(this.FullWarning()).ToBeVisibleAsync();

    public async Task ShouldKeepThePageBehindOutOfReachAsync() => (await this.core.Page.EvaluateAsync<string[]>(OutlinePageScripts.ControlsThatTakeTheKeyboardOutside, ExportTestIds.Sheet)).ShouldBeEmpty();

    public Task ShouldShowNoSheetAsync() => this.sheet.ShouldBeGoneAsync();

    public async Task ShouldAnnounceTheFileAsync(string name, int items) =>
        await this.phone.Messages.ShouldAnnounceAsync(Texts.OfExport(this.core.Language, ExportTexts.ExportedKeyOf(new(items)), items, name));

    public async Task ShouldSayThatTheFileWasNotSavedAsync() =>
        await this.phone.Messages.ShouldAnnounceAsync(Texts.OfExport(this.core.Language, ExportTexts.NotSaved));

    public async Task ShouldOfferOpmlAsLastTimeAsync()
    {
        await Assertions.Expect(this.sheet.Content.GetByRole(AriaRole.Radio).Last).ToBeCheckedAsync();
        await Assertions.Expect(this.sheet.Content.GetByTestId(TestIds.SheetOption).Last).ToContainTextAsync(Texts.OfExport(this.core.Language, ExportTexts.AsLastTime));
    }

    private ILocator MenuEntry() => this.phone.Focus.ItemMenuEntryNamed(Texts.OfExport(this.core.Language, ExportTexts.MenuEntry));

    private ILocator FullWarning() => this.sheet.Content.GetByText(Texts.OfExport(this.core.Language, ExportTexts.FullWarning));

    private ILocator Button(string textKey) => this.sheet.Button(Texts.OfExport(this.core.Language, textKey));
}
