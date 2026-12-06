using System.Text.RegularExpressions;
using Microsoft.Playwright;
using ThoughtTree.Client.Outline;
using ThoughtTree.Testing.Outline;

namespace ThoughtTree.Client.Specs.Support;

public sealed class Phone
{
    private const string ShownLinesScript = """
        ids => [...document.querySelectorAll(`[data-testid="${ids.item}"]`)].map(item => {
            const itemOf = element => element.closest(`[data-testid="${ids.item}"]`);
            let depth = 0;
            for (let outer = itemOf(item.parentElement); outer; outer = itemOf(outer.parentElement)) {
                depth++;
            }
            const title = [...item.querySelectorAll(`[data-testid="${ids.title}"]`)].find(found => itemOf(found) === item);
            const isEdited = title.tagName === 'INPUT';
            const text = isEdited ? title.value : title.querySelector('.untitled') ? '' : title.textContent.trim();
            return { depth, title: text, isEdited };
        })
        """;

    private const string LineOfTitleScript = """
        ({ ids, title }) => {
            const found = [...document.querySelectorAll(`[data-testid="${ids.title}"]`)].find(element => element.textContent.trim() === title);
            if (!found) {
                return null;
            }
            const line = found.closest(`[data-testid="${ids.line}"]`);
            const outline = document.querySelector(`[data-testid="${ids.outline}"]`);
            const lineBox = line.getBoundingClientRect();
            return {
                start: lineBox.left - outline.getBoundingClientRect().left,
                width: lineBox.width,
                outlineWidth: outline.clientWidth,
                lineBackground: getComputedStyle(line).backgroundColor,
                outlineBackground: getComputedStyle(outline).backgroundColor,
                divider: getComputedStyle(line).borderBottomStyle,
            };
        }
        """;

    private const double SubPixel = 0.5;

    private const string SolidDivider = "solid";

    private const string HoldsFocusScript = "element => element === document.activeElement";

    private const int TabsUntilFocused = 20;

    private const int LookUntilShown = 100;

    private static readonly TimeSpan PauseBetweenLooks = TimeSpan.FromMilliseconds(50);

    private const string ToolsOfDebugBuilds = "/_framework/dotnet-browser-tools/";

    private readonly IBrowserContext context;
    private readonly IPage page;
    private readonly List<string> errors = [];

    private Phone(IBrowserContext context, IPage page)
    {
        this.context = context;
        this.page = page;
        page.Console += (_, message) => this.RecordConsoleError(message);
        page.PageError += (_, error) => this.errors.Add(error);
        page.Response += (_, response) => this.RecordFailure(response);
    }

    public static async Task<Phone> OpenAsync(BrowserFixture browser, string locale = "en-US") =>
        await OpenAsync(browser, await browser.NewContextAsync("Pixel 7", locale));

    public static async Task<Phone> OpenAsync(BrowserFixture browser, Look look) =>
        await OpenAsync(browser, await browser.NewContextAsync(look.Device, "en-US", look.ColorScheme));

    public async Task SaveScreenshotAsync(string state, Look look) =>
        await this.page.ScreenshotAsync(new()
        {
            Path = Screenshots.PathOf(state, look),
            Animations = ScreenshotAnimations.Disabled,
            Caret = ScreenshotCaret.Hide,
        });

    private static async Task<Phone> OpenAsync(BrowserFixture browser, IBrowserContext context)
    {
        var phone = new Phone(context, await context.NewPageAsync());
        await phone.page.GotoAsync(browser.Address.ToString());
        await phone.page.GetByTestId(TestIds.Outline).WaitForAsync();
        return phone;
    }

    public async Task TapAsync(string title) =>
        await this.TitleLocator(title).TapAsync();

    public async Task TapControlAsync(string textKey) => await this.Control(textKey).TapAsync();

    public async Task TabToControlAsync(string textKey)
    {
        var control = this.Control(textKey);
        for (var press = 0; press < TabsUntilFocused; press++)
        {
            await this.PressAsync("Tab");
            if (await control.EvaluateAsync<bool>(HoldsFocusScript))
            {
                return;
            }
        }

        throw new InvalidOperationException($"Tab did not reach the control '{Texts.Of(textKey)}' in {TabsUntilFocused} presses.");
    }

    public async Task WriteAsync(params string[] lines)
    {
        await this.TypeLinesAsync(lines);
        await this.TapControlAsync(OutlineTexts.Done);
    }

    public async Task TypeLinesAsync(params string[] lines)
    {
        await this.TapControlAsync(OutlineTexts.AddHere);
        var level = 0;
        for (var index = 0; index < lines.Length; index++)
        {
            if (index > 0)
            {
                await this.PressAsync("Enter");
            }

            var wanted = Texts.LevelOf(lines[index]);
            for (; level < wanted; level++)
            {
                await this.TapControlAsync(OutlineTexts.Indent);
            }

            for (; level > wanted; level--)
            {
                await this.TapControlAsync(OutlineTexts.Outdent);
            }

            await this.TypeAsync(lines[index].Trim());
        }
    }

    public async Task TypeAsync(string text) => await this.page.Keyboard.TypeAsync(text);

    public async Task PressAsync(string key) => await this.page.Keyboard.PressAsync(key);

    public async Task ShouldShowAsync(string expected)
    {
        var shown = await this.ShownOutlineAsync();
        for (var look = 1; look < LookUntilShown && shown != expected; look++)
        {
            await this.page.WaitForTimeoutAsync((float)PauseBetweenLooks.TotalMilliseconds);
            shown = await this.ShownOutlineAsync();
        }

        shown.ShouldBe(expected);
    }

    public async Task TreeNameShouldBeAsync(string name) =>
        await Assertions.Expect(this.page.GetByTestId(TestIds.TreeName)).ToHaveTextAsync(name);

    public async Task LineShouldSpanTheOutlineTintedAsync(string title)
    {
        var ids = new { title = TestIds.ItemTitle, line = TestIds.ItemLine, outline = TestIds.Outline };
        var line = await this.page.EvaluateAsync<LineBox?>(LineOfTitleScript, new { ids, title })
            ?? throw new InvalidOperationException($"No line has the title '{title}'.");
        line.Start.ShouldBe(0, SubPixel);
        line.Width.ShouldBe(line.OutlineWidth, SubPixel);
        line.Divider.ShouldBe(SolidDivider);
        line.LineBackground.ShouldNotBe(line.OutlineBackground);
    }

    public async Task ShouldShowItemAsync(string title) =>
        await Assertions.Expect(this.TitleLocator(title)).ToBeVisibleAsync();

    public async Task FirstItemShouldBeAsync(string title) =>
        await Assertions.Expect(this.page.GetByTestId(TestIds.ItemTitle).First).ToHaveTextAsync(title);

    public async Task ShouldSelectAndFocusAsync(string title) =>
        await Assertions.Expect(this.page.GetByRole(AriaRole.Tree).GetByRole(AriaRole.Treeitem, new() { Name = title, Exact = true, Selected = true })).ToBeFocusedAsync();

    public async Task ShouldFocusLineAsync(string title) =>
        await Assertions.Expect(this.page.GetByRole(AriaRole.Tree).GetByRole(AriaRole.Treeitem, new() { Name = title, Exact = true })).ToBeFocusedAsync();

    public async Task ShouldFocusControlAsync(string textKey) => await Assertions.Expect(this.Control(textKey)).ToBeFocusedAsync();

    public async Task ShouldFocusTitleFieldAsync(string title)
    {
        var field = this.page.GetByRole(AriaRole.Textbox, new() { Name = Texts.Of(OutlineTexts.Title), Exact = true });
        await Assertions.Expect(field).ToBeFocusedAsync();
        await Assertions.Expect(field).ToHaveValueAsync(title);
    }

    public async Task ShouldOfferAsync(string textKey) => await Assertions.Expect(this.Control(textKey)).ToBeVisibleAsync();

    public async Task CloseAsync()
    {
        await this.context.CloseAsync();
        this.errors.ShouldBeEmpty();
    }

    private ILocator TitleLocator(string title) =>
        this.page.GetByTestId(TestIds.ItemTitle).Filter(new() { HasTextRegex = new Regex($"^{Regex.Escape(title)}$") });

    private ILocator Control(string textKey) =>
        this.page.GetByRole(AriaRole.Button, new() { Name = Texts.Of(textKey), Exact = true });

    private async Task<string> ShownOutlineAsync()
    {
        var lines = await this.page.EvaluateAsync<ShownLine[]>(ShownLinesScript, new { item = TestIds.Item, title = TestIds.ItemTitle });
        return OutlineText.Of(lines.Select(line => new OutlineTextLine(line.Depth, line.Title, line.IsEdited)));
    }

    private static bool IsFromToolsOfDebugBuilds(string url) => url.Contains(ToolsOfDebugBuilds, StringComparison.Ordinal);

    private void RecordFailure(IResponse response)
    {
        if (!response.Ok && !IsFromToolsOfDebugBuilds(response.Url))
        {
            this.errors.Add($"{response.Status} {response.Url}");
        }
    }

    private void RecordConsoleError(IConsoleMessage message)
    {
        if (message.Type == "error" && !IsFromToolsOfDebugBuilds(message.Location))
        {
            this.errors.Add(message.Text);
        }
    }

    private sealed record ShownLine
    {
        public int Depth { get; init; }

        public string Title { get; init; } = "";

        public bool IsEdited { get; init; }
    }

    private sealed record LineBox
    {
        public double Start { get; init; }

        public double Width { get; init; }

        public double OutlineWidth { get; init; }

        public string LineBackground { get; init; } = "";

        public string OutlineBackground { get; init; } = "";

        public string Divider { get; init; } = "";
    }
}
