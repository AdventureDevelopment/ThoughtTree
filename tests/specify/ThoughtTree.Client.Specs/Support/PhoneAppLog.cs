using System.Text.RegularExpressions;
using Microsoft.Playwright;
using ThoughtTree.Client.Diagnostics;

namespace ThoughtTree.Client.Specs.Support;

public sealed class PhoneAppLog
{
    private static readonly string[] ClipboardPermissions = ["clipboard-read", "clipboard-write"];

    private static readonly Regex Scripts = new(@"/js/[^/]+\.js$");

    private static readonly Regex NoteEditorScript = new(@"/js/note-editor[^/]*\.js$");

    private static readonly string[] ScriptsOfTheLog = ["page-reports", "input-cause", "edits-and-scrolls", "page-parts"];

    private static readonly TimeSpan LongerThanTheFirstTapTakes = TimeSpan.FromSeconds(2);

    private static readonly TimeSpan LongerThanATapIsRemembered = TimeSpan.FromSeconds(1);

    private readonly PageCore core;
    private readonly PhoneSheet sheet;

    public PhoneAppLog(Phone phone)
    {
        this.Phone = phone;
        this.core = phone.Core;
        this.sheet = new PhoneSheet(phone, TestIds.AppLogSheet);
    }

    public Phone Phone { get; }

    private ILocator Text => this.core.Page.GetByTestId(TestIds.AppLogText);

    private ILocator Switch => this.sheet.Content.GetByRole(AriaRole.Checkbox, new() { Name = this.Words(AppLogTexts.KeepALog), Exact = true });

    public static async Task<PhoneAppLog> OpenAsync(BrowserFixture browser) => new(await Phone.OpenAsync(browser));

    public static async Task<PhoneAppLog> OpenWithTreeAsync(BrowserFixture browser, string tree) => new(await Phone.OpenWithTreeAsync(browser, tree));

    public static async Task<PhoneAppLog> OpenInAPreviewAsync(BrowserFixture browser, string? tree = null) => new(await Phone.OpenInAPreviewAsync(browser, tree));

    public async Task OpenAsync()
    {
        await this.Phone.More.TapMoreAsync();
        await this.Phone.More.ChooseAppLogAsync();
        await this.sheet.ShouldHaveTheKeyboardAsync();
    }

    public async Task SwitchAsync() => await this.sheet.TapAsync(this.Switch);

    public async Task SwitchOnAndCloseAsync()
    {
        await this.OpenAsync();
        await this.SwitchAsync();
        await Assertions.Expect(this.Switch).ToBeCheckedAsync();
        await this.CloseAsync();
    }

    public async Task ReloadWhereALateScriptIsSlowAsync()
    {
        await this.core.Page.RouteAsync(Scripts, this.SlowDownOnceTheTreeShowsAsync);
        await this.Phone.ReloadAsync();
        await this.Phone.Drag.OutlineShouldBeAbleToKeepTheFingerAsync();
    }

    public async Task ReloadWhereTheNoteEditorIsSlowAsync()
    {
        await this.core.Page.RouteAsync(NoteEditorScript, async script =>
        {
            await Task.Delay(LongerThanATapIsRemembered);
            await script.ContinueAsync();
        });
        await this.Phone.ReloadAsync();
    }

    public async Task CloseTheSlowPageAsync()
    {
        await this.core.Page.UnrouteAllAsync(new() { Behavior = UnrouteBehavior.Wait });
        await this.Phone.CloseAsync();
    }

    public async Task CloseAsync()
    {
        await this.sheet.TapCloseAsync();
        await this.sheet.ShouldBeGoneAsync();
    }

    public async Task ReplaceTheTextAsync(string text) => await this.Text.FillAsync(text);

    public async Task CopyAsync()
    {
        await this.core.Page.Context.GrantPermissionsAsync(ClipboardPermissions);
        await this.TapAsync(AppLogTexts.Copy);
    }

    public async Task CopyInABrowserThatRefusesAsync()
    {
        await this.core.LetTheBrowserRefuseAsync(OutlinePageScripts.RefuseTheClipboard);
        await this.TapAsync(AppLogTexts.Copy);
    }

    public async Task RefuseTheStorageOnceStoredAsync()
    {
        (await this.core.LookUntilAsync(async () => await this.core.Page.EvaluateAsync<bool>(OutlinePageScripts.AppLogIsStored), true)).ShouldBeTrue();
        await this.core.LetTheBrowserRefuseAsync(OutlinePageScripts.RefuseTheStorage);
    }

    public async Task ClearAsync() => await this.TapAsync(AppLogTexts.Clear);

    public async Task ShouldHaveTheKeyboardAsync() => await this.sheet.ShouldHaveTheKeyboardAsync();

    public async Task ShouldBeGoneAsync() => await this.sheet.ShouldBeGoneAsync();

    public async Task ShouldBeOffAsync()
    {
        await Assertions.Expect(this.Switch).Not.ToBeCheckedAsync();
        await this.ShouldSayAsync(AppLogTexts.Off);
        await Assertions.Expect(this.Text).ToHaveCountAsync(0);
    }

    public async Task ShouldBeOnWithoutASwitchAsync()
    {
        await Assertions.Expect(this.sheet.Content.GetByRole(AriaRole.Checkbox)).ToHaveCountAsync(0);
        await this.ShouldSayAsync(AppLogTexts.TestVersion);
    }

    public async Task ShouldSayAsync(string textKey) => await Assertions.Expect(this.sheet.Content.GetByText(this.Words(textKey))).ToBeVisibleAsync();

    public async Task ShouldAnnounceTheCopyAsync() => await this.Phone.Messages.ShouldAnnounceAsync(this.Words(AppLogTexts.Copied));

    public async Task ShouldHoldAsync(string line) => await Assertions.Expect(this.Text).ToHaveValueAsync(new Regex(Regex.Escape(line)));

    public async Task ShouldHoldLinesLikeAsync(string pattern) => await Assertions.Expect(this.Text).ToHaveValueAsync(new Regex(pattern));

    public async Task ShouldHoldOnceAsync(string line) => await Assertions.Expect(this.Text).ToHaveValueAsync(new Regex($@"^(?:(?!{Regex.Escape(line)})[\s\S])*{Regex.Escape(line)}(?:(?!{Regex.Escape(line)})[\s\S])*$"));

    public async Task ShouldNotHoldAsync(string text) => await Assertions.Expect(this.Text).Not.ToHaveValueAsync(new Regex(Regex.Escape(text), RegexOptions.IgnoreCase));

    public async Task ShouldHaveCopiedAsync(string text) => (await this.core.Page.EvaluateAsync<string>(OutlinePageScripts.ReadClipboard)).ShouldBe(text);

    public async Task ShouldHaveTheTextSelectedAsync() => (await this.Text.EvaluateAsync<bool>(OutlinePageScripts.IsSelectedWhole)).ShouldBeTrue();

    private async Task SlowDownOnceTheTreeShowsAsync(IRoute script)
    {
        if (await this.core.Page.GetByTestId(TestIds.Outline).IsVisibleAsync() && ScriptsOfTheLog.Any(script.Request.Url.Contains))
        {
            await Task.Delay(LongerThanTheFirstTapTakes);
        }

        await script.ContinueAsync();
    }

    private string Words(string textKey) => Texts.OfAppLog(this.core.Language, textKey);

    private async Task TapAsync(string textKey) => await this.sheet.TapAsync(this.sheet.Button(this.Words(textKey)));
}
