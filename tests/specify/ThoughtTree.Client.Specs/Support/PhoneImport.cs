using System.Text;
using Microsoft.Playwright;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Client.Import;
using ThoughtTree.Client.Outline;

namespace ThoughtTree.Client.Specs.Support;

public sealed class PhoneImport
{
    private const string AnyType = "application/octet-stream";

    private const int MoreSlicesThanALargeFileTakes = 10;

    private static readonly TimeSpan LongerThanASlice = TimeSpan.FromMilliseconds(60);

    private readonly Phone phone;
    private readonly PageCore core;
    private readonly PhoneSheet sheet;

    public PhoneImport(Phone phone)
    {
        this.phone = phone;
        this.core = phone.Core;
        this.sheet = new PhoneSheet(phone, TestIds.ImportSheet);
    }

    public static async Task<(Phone Phone, PhoneImport Import)> OpenWithIdeasAsync(BrowserFixture browser)
    {
        var phone = await Phone.OpenAsync(browser);
        await phone.WriteAsync("Ideas", "  Draft");
        return (phone, new PhoneImport(phone));
    }

    public Task ChooseFileForAsync(string title, string name, string content) => this.ChooseFileForAsync(title, name, Encoding.UTF8.GetBytes(content));

    public async Task ChooseFileForAsync(string title, string name, byte[] content)
    {
        await this.sheet.OpenTheItemMenuOfAsync(title);
        await this.ChooseWhileAsync(() => this.phone.Focus.ChooseInItemMenuAsync(OutlineTexts.Import), name, content);
    }

    public async Task ChooseFileOnDiskForAsync(string title, string path)
    {
        await this.sheet.OpenTheItemMenuOfAsync(title);
        var chooser = await this.core.Page.RunAndWaitForFileChooserAsync(() => this.phone.Focus.ChooseInItemMenuAsync(OutlineTexts.Import));
        await chooser.SetFilesAsync(path);
    }

    public async Task ChooseWhileAsync(Func<Task> action, string name, string content) => await this.ChooseWhileAsync(action, name, Encoding.UTF8.GetBytes(content));

    public async Task ChooseAnotherAsync(string name, string content) =>
        await this.ChooseWhileAsync(() => this.sheet.TapAsync(this.Button(ImportTexts.ChooseAnother)), name, content);

    public async Task KeepAsOneNoteAsync() => await this.sheet.TapAsync(this.Option(ImportTexts.KeepAsOneNote));

    public async Task ShowOtherEncodingsAsync() => await this.sheet.TapAsync(this.Button(ImportTexts.OtherEncoding));

    public async Task ChooseEncodingAsync(string textKey) => await this.sheet.TapAsync(this.Option(textKey));

    public async Task TapImportAsync(int items) => await this.sheet.TapAsync(this.ImportButton(items));

    public async Task TapCancelAsync() => await this.sheet.TapAsync(this.Band().GetByRole(AriaRole.Button));

    public async Task SlowTheDeviceDownAsync() =>
        await this.core.Page.EvaluateAsync(OutlinePageScripts.LetTimePassWithEachLook, LongerThanASlice.TotalSeconds);

    public async Task LetItEndAsync()
    {
        for (var slice = 0; slice < MoreSlicesThanALargeFileTakes; slice++)
        {
            await this.phone.AdvanceTimeAsync(LongerThanASlice);
        }
    }

    public async Task ShouldShowTheSheetWithTheKeyboardAsync(string title)
    {
        await this.sheet.ShouldHaveTheKeyboardAsync();
        await Assertions.Expect(this.sheet.Content).ToHaveAccessibleNameAsync(this.Text(ImportTexts.Title, title));
    }

    public async Task ShouldSayAsync(string textKey, params object[] values) => await Assertions.Expect(this.sheet.Content).ToContainTextAsync(this.Text(textKey, values));

    public async Task ShouldShowWordsAsync(string words) => await Assertions.Expect(this.sheet.Content).ToContainTextAsync(words);

    public async Task ShouldOfferAsync(int items) => await Assertions.Expect(this.ImportButton(items)).ToBeEnabledAsync();

    public async Task ShouldOfferNoImportAsync() => await Assertions.Expect(this.sheet.Content.GetByRole(AriaRole.Button)).ToHaveCountAsync(2);

    public Task ShouldShowNoSheetAsync() => this.sheet.ShouldBeGoneAsync();

    public async Task ShouldAnnounceTheImportAsync(int items, string into) =>
        await this.phone.Messages.ShouldAnnounceAsync(this.Text(new ItemCount(items).OneOrMany(ImportTexts.ImportedOne, ImportTexts.ImportedMany), items, into));

    public async Task ShouldShowProgressAsync(int done, int total) => await Assertions.Expect(this.Band()).ToContainTextAsync($"{this.Text(ImportTexts.Adding)} {this.Text(ImportTexts.AddedSoFar, done, total)}");

    public async Task ShouldAnnounceTheImportWithoutItsCountAsync() => await Assertions.Expect(this.Band().GetByRole(AriaRole.Status)).ToHaveTextAsync(this.Text(ImportTexts.Adding));

    public async Task ShouldShowNoBandAsync() => await Assertions.Expect(this.Band()).ToHaveCountAsync(0);

    private async Task ChooseWhileAsync(Func<Task> action, string name, byte[] content)
    {
        var chooser = await this.core.Page.RunAndWaitForFileChooserAsync(action);
        await chooser.SetFilesAsync(new FilePayload { Name = name, MimeType = AnyType, Buffer = content });
        await Assertions.Expect(this.sheet.Content).ToContainTextAsync(name);
    }

    private string Text(string textKey, params object[] values) => Texts.OfImport(this.core.Language, textKey, values);

    private ILocator Band() => this.core.Page.GetByTestId(TestIds.ImportBand);

    private ILocator Button(string textKey) => this.sheet.Button(this.Text(textKey));

    private ILocator Option(string textKey) => this.sheet.Content.GetByRole(AriaRole.Radio, new() { Name = this.Text(textKey) });

    private ILocator ImportButton(int items) =>
        this.sheet.Button(this.Text(new ItemCount(items).OneOrMany(ImportTexts.ImportOne, ImportTexts.ImportMany), items));
}
