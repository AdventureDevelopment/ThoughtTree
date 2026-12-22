using System.Text;
using Microsoft.Playwright;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Client.Import;
using ThoughtTree.Client.Outline;

namespace ThoughtTree.Client.Specs.Support;

public sealed class PhoneImport
{
    private const string AnyType = "application/octet-stream";

    private static readonly TimeSpan LongerThanASlice = TimeSpan.FromMilliseconds(60);

    private readonly Phone phone;
    private readonly PageCore core;

    public PhoneImport(Phone phone)
    {
        this.phone = phone;
        this.core = phone.Core;
    }

    public Task ChooseFileForAsync(string title, string name, string content) => this.ChooseFileForAsync(title, name, Encoding.UTF8.GetBytes(content));

    public async Task ChooseFileForAsync(string title, string name, byte[] content)
    {
        await this.OpenTheItemMenuOfAsync(title);
        await this.ChooseWhileAsync(() => this.phone.Focus.ChooseInItemMenuAsync(OutlineTexts.Import), name, content);
    }

    public async Task ChooseFileOnDiskForAsync(string title, string path)
    {
        await this.OpenTheItemMenuOfAsync(title);
        var chooser = await this.core.Page.RunAndWaitForFileChooserAsync(() => this.phone.Focus.ChooseInItemMenuAsync(OutlineTexts.Import));
        await chooser.SetFilesAsync(path);
    }

    public async Task ChooseWhileAsync(Func<Task> action, string name, string content) => await this.ChooseWhileAsync(action, name, Encoding.UTF8.GetBytes(content));

    public async Task ChooseAnotherAsync(string name, string content) =>
        await this.ChooseWhileAsync(() => this.core.TapThenWaitForNextFrameAsync(this.Button(ImportTexts.ChooseAnother)), name, content);

    public async Task KeepAsOneNoteAsync() => await this.core.TapThenWaitForNextFrameAsync(this.Option(ImportTexts.KeepAsOneNote));

    public async Task ShowOtherEncodingsAsync() => await this.core.TapThenWaitForNextFrameAsync(this.Button(ImportTexts.OtherEncoding));

    public async Task ChooseEncodingAsync(string textKey) => await this.core.TapThenWaitForNextFrameAsync(this.Option(textKey));

    public async Task TapImportAsync(int items) => await this.core.TapThenWaitForNextFrameAsync(this.ImportButton(items));

    public async Task TapImportWithoutWaitingAsync(int items) => await this.ImportButton(items).ClickAsync();

    public async Task TapCancelAsync() => await this.core.TapThenWaitForNextFrameAsync(this.Band().GetByRole(AriaRole.Button));

    public async Task SlowTheDeviceDownAsync() =>
        await this.core.Page.EvaluateAsync(OutlinePageScripts.LetTimePassWithEachLook, LongerThanASlice.TotalSeconds);

    public async Task ShouldShowTheSheetWithTheKeyboardAsync(string title)
    {
        await Assertions.Expect(this.Sheet()).ToBeFocusedAsync();
        await Assertions.Expect(this.Sheet()).ToHaveAccessibleNameAsync(this.Text(ImportTexts.Title, title));
    }

    public async Task ShouldSayAsync(string textKey, params object[] values) => await Assertions.Expect(this.Sheet()).ToContainTextAsync(this.Text(textKey, values));

    public async Task ShouldShowWordsAsync(string words) => await Assertions.Expect(this.Sheet()).ToContainTextAsync(words);

    public async Task ShouldOfferAsync(int items) => await Assertions.Expect(this.ImportButton(items)).ToBeEnabledAsync();

    public async Task ShouldOfferNoImportAsync() => await Assertions.Expect(this.Sheet().GetByRole(AriaRole.Button)).ToHaveCountAsync(2);

    public async Task ShouldShowNoSheetAsync() => await Assertions.Expect(this.Sheet()).ToHaveCountAsync(0);

    public async Task ShouldAnnounceTheImportAsync(int items, string into) =>
        await this.phone.Messages.ShouldAnnounceAsync(this.Text(new ItemCount(items).OneOrMany(ImportTexts.ImportedOne, ImportTexts.ImportedMany), items, into));

    public async Task ShouldShowProgressAsync(int done, int total) => await Assertions.Expect(this.Band()).ToContainTextAsync(this.Text(ImportTexts.Adding, done, total));

    public async Task ShouldSayThatItDrawsAsync(int items) => await Assertions.Expect(this.Band()).ToContainTextAsync(this.Text(ImportTexts.Drawing, items));

    public async Task ShouldShowNoBandAsync() => await Assertions.Expect(this.Band()).ToHaveCountAsync(0);

    private async Task OpenTheItemMenuOfAsync(string title)
    {
        await this.phone.SelectAsync(title);
        await this.phone.Focus.TapItemMenuAsync();
    }

    private async Task ChooseWhileAsync(Func<Task> action, string name, byte[] content)
    {
        var chooser = await this.core.Page.RunAndWaitForFileChooserAsync(action);
        await chooser.SetFilesAsync(new FilePayload { Name = name, MimeType = AnyType, Buffer = content });
        await Assertions.Expect(this.Sheet()).ToContainTextAsync(name);
    }

    private string Text(string textKey, params object[] values) => Texts.OfImport(this.core.Language, textKey, values);

    private ILocator Sheet() => this.core.Page.GetByTestId(TestIds.ImportSheet);

    private ILocator Band() => this.core.Page.GetByTestId(TestIds.ImportBand);

    private ILocator Button(string textKey) => this.Sheet().GetByRole(AriaRole.Button, new() { Name = this.Text(textKey), Exact = true });

    private ILocator Option(string textKey) => this.Sheet().GetByRole(AriaRole.Radio, new() { Name = this.Text(textKey) });

    private ILocator ImportButton(int items) =>
        this.Sheet().GetByRole(AriaRole.Button, new() { Name = this.Text(new ItemCount(items).OneOrMany(ImportTexts.ImportOne, ImportTexts.ImportMany), items), Exact = true });
}
