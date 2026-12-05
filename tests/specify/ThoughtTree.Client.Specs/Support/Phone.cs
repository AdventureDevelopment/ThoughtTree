using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace ThoughtTree.Client.Specs.Support;

/// <summary>The client open in a phone-sized browser with touch, driven by test ids and accessible names (architecture.md section 8).</summary>
public sealed class Phone
{
    private const string OutlineScript = """
        () => [...document.querySelectorAll('[data-testid="item"]')].map(item => {
            let depth = 0;
            for (let outer = item.parentElement.closest('[data-testid="item"]'); outer; outer = outer.parentElement.closest('[data-testid="item"]')) {
                depth++;
            }
            const title = [...item.querySelectorAll('[data-testid="item-title"]')].find(found => found.closest('[data-testid="item"]') === item);
            const text = title.tagName === 'INPUT' ? title.value + '|' : title.textContent.trim();
            return '  '.repeat(depth) + '- ' + text;
        }).join('\n')
        """;

    private const string ToolsOfDebugBuilds = "/_framework/dotnet-browser-tools/";

    private static readonly TimeSpan PatienceForTheScreen = TimeSpan.FromSeconds(5);

    private readonly IBrowserContext context;
    private readonly IPage page;
    private readonly List<string> errors = [];

    private Phone(IBrowserContext context, IPage page)
    {
        this.context = context;
        this.page = page;
        page.Console += (_, message) => this.RecordError(message);
        page.PageError += (_, error) => this.errors.Add(error);
        page.Response += (_, response) => this.RecordFailure(response);
    }

    public static async Task<Phone> OpenAsync(IBrowserContext context, Uri address)
    {
        var phone = new Phone(context, await context.NewPageAsync());
        await phone.page.GotoAsync(address.ToString());
        await phone.page.GetByTestId(TestIds.Outline).WaitForAsync();
        return phone;
    }

    public async Task TapAsync(string title) =>
        await this.page.GetByTestId(TestIds.ItemTitle).Filter(new() { HasTextRegex = new Regex($"^{Regex.Escape(title)}$") }).TapAsync();

    public async Task TapControlAsync(string textKey) => await this.Control(textKey).TapAsync();

    public async Task TypeAsync(string text) => await this.page.Keyboard.TypeAsync(text);

    public async Task PressAsync(string key) => await this.page.Keyboard.PressAsync(key);

    /// <summary>Waits until the outline shows the expected lines; the line being edited ends in a caret "|".</summary>
    public async Task ShouldShowAsync(string expected)
    {
        try
        {
            await this.page.WaitForFunctionAsync($"expected => ({OutlineScript})() === expected", expected, new() { Timeout = (float)PatienceForTheScreen.TotalMilliseconds });
        }
        catch (TimeoutException)
        {
            (await this.page.EvaluateAsync<string>(OutlineScript)).ShouldBe(expected);
        }
    }

    public async Task FirstItemShouldBeAsync(string title) =>
        await Assertions.Expect(this.page.GetByTestId(TestIds.ItemTitle).First).ToHaveTextAsync(title);

    /// <summary>Checks that the line with this title is the selected item of the outline's tree and holds the keyboard focus.</summary>
    public async Task ShouldSelectAndFocusAsync(string title) =>
        await Assertions.Expect(this.page.GetByRole(AriaRole.Tree).GetByRole(AriaRole.Treeitem, new() { Name = title, Exact = true, Selected = true })).ToBeFocusedAsync();

    public async Task ShouldOfferAsync(string textKey) => await Assertions.Expect(this.Control(textKey)).ToBeVisibleAsync();

    public async Task CloseAsync()
    {
        await this.context.CloseAsync();
        this.errors.ShouldBeEmpty();
    }

    private ILocator Control(string textKey) =>
        this.page.GetByRole(AriaRole.Button, new() { Name = Texts.Of(textKey), Exact = true });

    private void RecordFailure(IResponse response)
    {
        if (!response.Ok && !response.Url.Contains(ToolsOfDebugBuilds, StringComparison.Ordinal))
        {
            this.errors.Add($"{response.Status} {response.Url}");
        }
    }

    private void RecordError(IConsoleMessage message)
    {
        if (message.Type == "error" && !message.Text.StartsWith("Failed to load resource", StringComparison.Ordinal))
        {
            this.errors.Add(message.Text);
        }
    }
}
