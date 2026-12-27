using System.Reflection;
using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;

namespace ThoughtTree.Client.Trial.Specs.Support;

public sealed class TrialPhone
{
    private const string HostAssembly = "ThoughtTree.Client.Trial.SpecHost";

    private const string Row = "row";

    private const string ComposedText = "text";

    private const int MostMilliseconds = 10_000;

    private static readonly string[] NotFromTheApp = ["favicon", "_framework/dotnet-browser-tools"];

    private readonly List<string> errors = [];

    private TrialPhone(IPage page)
    {
        this.Page = page;
        page.Console += (_, message) => this.Note(message.Type == "error" && !NotFromTheApp.Any(part => message.Location.Contains(part, StringComparison.Ordinal)), $"{message.Text} {message.Location}");
        page.PageError += (_, error) => this.Note(true, error);
    }

    public IPage Page { get; }

    public IReadOnlyList<string> Errors => this.errors;

    private ILocator Field => this.Page.GetByTestId("title-input");

    private ILocator Buttons => this.Page.GetByRole(AriaRole.Button);

    private ILocator Sheet => this.Page.GetByRole(AriaRole.Dialog);

    private ILocator Rows => this.Page.GetByTestId(Row);

    public static async Task<TrialPhone> OpenAsync(IPage page, Uri address)
    {
        ArgumentNullException.ThrowIfNull(page);
        var phone = new TrialPhone(page);
        page.SetDefaultTimeout(MostMilliseconds);
        await page.AddInitScriptAsync($"{ScriptText()}\nObject.assign(window, {{ tapInOneTask, setHidden, caretOfTheField }});");
        await page.GotoAsync(address.ToString());
        await page.Locator("main").WaitForAsync(new() { State = WaitForSelectorState.Attached });
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        return phone;
    }

    public Task TapAsync(string title) => this.RowOf(title).TapAsync();

    public Task TapTreeNameAsync() => this.Page.GetByTestId("tree-name").TapAsync();

    public Task TapButtonAsync(string text) => this.Buttons.Filter(new() { HasText = text }).TapAsync();

    public async Task SelectByKeyboardAsync(string title)
    {
        await this.RowOf(title).FocusAsync();
        await this.PressAsync("Enter");
    }

    public async Task ComposeAsync(params string[] steps)
    {
        var session = await this.Page.Context.NewCDPSessionAsync(this.Page);
        foreach (var step in steps)
        {
            await session.SendAsync("Input.imeSetComposition", new() { [ComposedText] = step, ["selectionStart"] = step.Length, ["selectionEnd"] = step.Length });
        }

        await session.SendAsync("Input.insertText", new() { [ComposedText] = steps[^1] });
    }

    public async Task OpenTitleAsync(string title)
    {
        await this.TapAsync(title);
        await this.TapAsync(title);
        await this.Field.WaitForAsync();
    }

    public Task<string> TapInOneTaskAsync(string title) => this.Page.EvaluateAsync<string>("([row, title]) => tapInOneTask(row, title)", new[] { Row, title });

    public Task TypeAsync(string text) => this.Page.Keyboard.TypeAsync(text);

    public Task PressAsync(string key) => this.Page.Keyboard.PressAsync(key);

    public Task PlaceCaretAsync(int position) => this.Field.EvaluateAsync("(field, position) => field.setSelectionRange(position, position)", position);

    public Task HideAsync() => this.Page.EvaluateAsync("setHidden(true)");

    public Task ShowAsync() => this.Page.EvaluateAsync("setHidden(false)");

    public Task ArriveAsync(string hook, params object[] arguments) =>
        this.Page.EvaluateAsync("([assembly, hook, given]) => DotNet.invokeMethodAsync(assembly, hook, ...given)", new object[] { HostAssembly, hook, arguments });

    public async Task ShouldHaveTheCaretAtAsync(int position) => (await this.Page.EvaluateAsync<int>("caretOfTheField()")).ShouldBe(position);

    public Task ShouldShowRowsAsync(params string[] titles) => Expect(this.Rows).ToHaveTextAsync(titles);

    public Task ShouldWriteAsync(string text) => Expect(this.Field).ToHaveValueAsync(text);

    public Task ShouldHaveTheKeyboardAsync() => Expect(this.Field).ToBeFocusedAsync();

    public Task ShouldNotBeWritingAsync() => Expect(this.Field).ToHaveCountAsync(0);

    public Task ShouldSelectAsync(string title) => Expect(this.RowOf(title)).ToHaveAttributeAsync("aria-selected", "true");

    public Task ShouldShowButtonAsync(string text) => Expect(this.Buttons.Filter(new() { HasText = text })).ToBeVisibleAsync();

    public Task ShouldShowNoButtonAsync() => Expect(this.Buttons).ToHaveCountAsync(0);

    public Task ShouldShowSheetWithTheKeyboardAsync() => Expect(this.Sheet).ToBeFocusedAsync();

    public Task ShouldShowNoSheetAsync() => Expect(this.Sheet).ToHaveCountAsync(0);

    public async Task ShouldHoldInTheClipboardAsync(string part) =>
        (await this.Page.EvaluateAsync<string>("navigator.clipboard.readText()")).ShouldContain(part);

    public async Task SaveScreenshotAsync(string name)
    {
        await this.Page.EvaluateAsync("document.fonts.ready.then(() => true)");
        await this.Page.ScreenshotAsync(new() { Path = Path.Combine(AppContext.BaseDirectory, "screenshots", $"{name}.png") });
    }

    private static string ScriptText()
    {
        using var reader = new StreamReader(Assembly.GetExecutingAssembly().GetManifestResourceStream("trial.js")!);
        return reader.ReadToEnd();
    }

    private ILocator RowOf(string title) => this.Rows.Filter(new() { HasTextRegex = new($"^\\s*{title}\\s*$") });

    private void Note(bool isError, string text)
    {
        if (isError)
        {
            this.errors.Add(text);
        }
    }
}
