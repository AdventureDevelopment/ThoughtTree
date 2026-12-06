using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.Playwright;
using ThoughtTree.Client.Outline;
using ThoughtTree.Testing.Outline;

namespace ThoughtTree.Client.Specs.Support;

/// <summary>The client open in a phone-sized browser with touch, driven by test ids and accessible names (architecture.md section 8).</summary>
public sealed class Phone
{
    private const string ShownLinesScript = """
        () => [...document.querySelectorAll('[data-testid="item"]')].map(item => {
            let depth = 0;
            for (let outer = item.parentElement.closest('[data-testid="item"]'); outer; outer = outer.parentElement.closest('[data-testid="item"]')) {
                depth++;
            }
            const title = [...item.querySelectorAll('[data-testid="item-title"]')].find(found => found.closest('[data-testid="item"]') === item);
            const isEdited = title.tagName === 'TEXTAREA';
            const text = isEdited ? title.value : title.querySelector('.untitled') ? '' : title.textContent.trim();
            return { depth, title: text, isEdited };
        })
        """;

    private const string EditedLineScript = """
        () => {
            const field = document.querySelector('textarea[data-testid="item-title"]');
            const line = field.closest('[data-testid="item-line"]');
            const outline = document.querySelector('[data-testid="outline"]');
            const probe = document.createElement('span');
            probe.style.color = 'var(--accent)';
            document.body.append(probe);
            const accent = getComputedStyle(probe).color;
            probe.remove();
            const fieldStyle = getComputedStyle(field);
            return {
                lineBackground: getComputedStyle(line).backgroundColor,
                outlineBackground: getComputedStyle(outline).backgroundColor,
                fieldBackground: fieldStyle.backgroundColor,
                fieldBorder: fieldStyle.borderTopStyle,
                fieldOutline: fieldStyle.outlineStyle,
                caret: fieldStyle.caretColor,
                accent,
            };
        }
        """;

    private const string LineOfTitleScript = """
        title => {
            const found = [...document.querySelectorAll('[data-testid="item-title"]')].find(element => element.textContent.trim() === title);
            const line = found.closest('[data-testid="item-line"]');
            const outline = document.querySelector('[data-testid="outline"]');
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

    private const string LinesOfTitleScript = """
        title => {
            const found = [...document.querySelectorAll('[data-testid="item-title"]')]
                .find(element => (element.tagName === 'TEXTAREA' ? element.value : element.textContent).trim() === title);
            const style = getComputedStyle(found);
            const textHeight = found.clientHeight - parseFloat(style.paddingTop) - parseFloat(style.paddingBottom);
            return Math.round(textHeight / parseFloat(style.lineHeight));
        }
        """;

    private const string TitlesWithLineBreakScript = """
        () => [...document.querySelectorAll('[data-testid="item-title"]')]
            .map(element => element.tagName === 'TEXTAREA' ? element.value : element.textContent.trim())
            .filter(title => /[\r\n]/.test(title))
        """;

    private const string TransparentColour = "rgba(0, 0, 0, 0)";

    private const string NoStyle = "none";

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

    /// <summary>Opens the app on a phone whose device language is the given locale, for example "de-DE".</summary>
    public static async Task<Phone> OpenAsync(BrowserFixture browser, string locale = "en-US") =>
        await OpenAsync(browser, await browser.NewContextAsync("Pixel 7", locale));

    /// <summary>Opens the app in English on the device and colour scheme of the look; a tablet is driven like a phone.</summary>
    public static async Task<Phone> OpenAsync(BrowserFixture browser, Look look) =>
        await OpenAsync(browser, await browser.NewContextAsync(look.Device, "en-US", look.ColorScheme));

    /// <summary>Saves what the screen shows as a PNG under <see cref="Screenshots.Directory"/>; nothing compares it.</summary>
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
        await this.page.GetByTestId(TestIds.ItemTitle).Filter(new() { HasTextRegex = new Regex($"^{Regex.Escape(title)}$") }).TapAsync();

    public async Task TapControlAsync(string textKey) => await this.Control(textKey).TapAsync();

    /// <summary>Adds the lines after the selected line, nesting each by its leading pairs of spaces with Indent and Outdent of the editing toolbar, and taps Done.</summary>
    public async Task WriteAsync(params string[] lines)
    {
        await this.TypeLinesAsync(lines);
        await this.TapControlAsync(OutlineTexts.Done);
    }

    /// <summary>Adds the lines as <see cref="WriteAsync"/> does, but leaves the last line being typed.</summary>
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

    /// <summary>Waits until the outline shows the expected lines; the line being edited ends in a caret "|".</summary>
    public async Task ShouldShowAsync(string expected) =>
        (await this.LookUntilAsync(this.ShownOutlineAsync, expected)).ShouldBe(expected);

    public async Task EditedLineShouldBeTintedWithTheAccentCaretAsync()
    {
        var line = await this.page.EvaluateAsync<JsonElement>(EditedLineScript);
        line.GetProperty("lineBackground").GetString().ShouldNotBe(line.GetProperty("outlineBackground").GetString());
        line.GetProperty("fieldBackground").GetString().ShouldBe(TransparentColour);
        line.GetProperty("fieldBorder").GetString().ShouldBe(NoStyle);
        line.GetProperty("fieldOutline").GetString().ShouldBe(NoStyle);
        line.GetProperty("caret").GetString().ShouldBe(line.GetProperty("accent").GetString());
    }

    public async Task TitleShouldTakeLinesAsync(string title, int lines) =>
        (await this.LookUntilAsync(() => this.page.EvaluateAsync<int>(LinesOfTitleScript, title), lines)).ShouldBe(lines);

    public async Task TitlesShouldHaveNoLineBreakAsync() =>
        (await this.page.EvaluateAsync<string[]>(TitlesWithLineBreakScript)).ShouldBeEmpty();

    public async Task TreeNameShouldBeAsync(string name) =>
        await Assertions.Expect(this.page.GetByTestId(TestIds.TreeName)).ToHaveTextAsync(name);

    public async Task LineShouldSpanTheOutlineTintedAsync(string title)
    {
        var line = await this.page.EvaluateAsync<JsonElement>(LineOfTitleScript, title);
        line.GetProperty("start").GetDouble().ShouldBe(0, 0.5);
        line.GetProperty("width").GetDouble().ShouldBe(line.GetProperty("outlineWidth").GetDouble(), 0.5);
        line.GetProperty("divider").GetString().ShouldBe("solid");
        line.GetProperty("lineBackground").GetString().ShouldNotBe(line.GetProperty("outlineBackground").GetString());
    }

    public async Task FirstItemShouldBeAsync(string title) =>
        await Assertions.Expect(this.page.GetByTestId(TestIds.ItemTitle).First).ToHaveTextAsync(title);

    /// <summary>Checks that the line with this title is the selected item of the outline's tree and holds the keyboard focus.</summary>
    public async Task ShouldSelectAndFocusAsync(string title) =>
        await Assertions.Expect(this.page.GetByRole(AriaRole.Tree).GetByRole(AriaRole.Treeitem, new() { Name = title, Exact = true, Selected = true })).ToBeFocusedAsync();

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

    private async Task<T> LookUntilAsync<T>(Func<Task<T>> look, T wanted)
    {
        var seen = await look();
        for (var looks = 1; looks < LookUntilShown && !EqualityComparer<T>.Default.Equals(seen, wanted); looks++)
        {
            await this.page.WaitForTimeoutAsync((float)PauseBetweenLooks.TotalMilliseconds);
            seen = await look();
        }

        return seen;
    }

    private ILocator Control(string textKey) =>
        this.page.GetByRole(AriaRole.Button, new() { Name = Texts.Of(textKey), Exact = true });

    private async Task<string> ShownOutlineAsync()
    {
        var lines = await this.page.EvaluateAsync<JsonElement>(ShownLinesScript);
        return OutlineText.Of(lines.EnumerateArray().Select(line => new OutlineTextLine(
            line.GetProperty("depth").GetInt32(), line.GetProperty("title").GetString()!, line.GetProperty("isEdited").GetBoolean())));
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
}
