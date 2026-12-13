using System.Globalization;
using System.Net;
using System.Text.RegularExpressions;
using Microsoft.Playwright;
using ThoughtTree.Client.Outline;
using ThoughtTree.Testing.Outline;

namespace ThoughtTree.Client.Specs.Support;

public sealed partial class Phone
{
    private const string TransparentColour = "rgba(0, 0, 0, 0)";

    private const string NoStyle = "none";

    private const string TitleSeparator = ", ";

    private const double SubPixel = 0.5;

    private const string SolidDivider = "solid";

    private const int TabsUntilFocused = 20;

    private static readonly TimeSpan LookingTime = TimeSpan.FromSeconds(5);

    private const string ToolsOfDebugBuilds = "/_framework/dotnet-browser-tools/";

    private static readonly object OutlineIds = new
    {
        item = TestIds.Item,
        title = TestIds.ItemTitle,
        node = TestIds.Node,
        note = TestIds.NodeNote,
        dot = TestIds.MarkDot,
        arrow = TestIds.MarkArrow,
        outline = TestIds.Outline,
        transparent = TransparentColour,
    };

    private readonly BrowserFixture browser;
    private readonly IPage page;
    private readonly CultureInfo language;
    private readonly List<string> errors = [];

    private Phone(BrowserFixture browser, IPage page, CultureInfo language)
    {
        this.browser = browser;
        this.page = page;
        this.language = language;
        page.Console += this.RecordConsoleError;
        page.PageError += this.RecordPageError;
        page.Response += this.RecordFailure;
    }

    public static async Task<Phone> OpenAsync(BrowserFixture browser, string locale = Locales.English) =>
        await OpenAsync(browser, Devices.WidePhone, locale, ColorScheme.Light, PageSettings.Default);

    public static async Task<Phone> OpenAsync(BrowserFixture browser, Look look) => await OpenAsync(browser, look, PageSettings.Default);

    public static async Task<Phone> OpenAsync(BrowserFixture browser, Look look, PageSettings settings) =>
        await OpenAsync(browser, look.Device, look.Locale, look.ColorScheme, settings);

    public async Task SaveScreenshotAsync(string state, Look look) => await this.SaveScreenshotAsync(state, look, ScreenshotAnimations.Disabled);

    public async Task SaveScreenshotWithRunningAnimationsAsync(string state, Look look) => await this.SaveScreenshotAsync(state, look, ScreenshotAnimations.Allow);

    public async Task TapAsync(string title) =>
        await this.TapThenWaitForNextFrameAsync(this.TitleLocator(title));

    public async Task EditAsync(string title)
    {
        await this.TapAsync(title);
        await this.TapAsync(title);
    }

    public async Task WaitUntilSelectedAsync(string title) => await this.ShouldSelectAndFocusAsync(title);

    public async Task WaitUntilShownAsync(string outline) => await this.ShouldShowAsync(outline);

    public async Task TapControlAsync(string textKey) => await this.TapThenWaitForNextFrameAsync(this.Control(textKey));

    public async Task TabToControlAsync(string textKey)
    {
        var control = this.Control(textKey);
        for (var press = 0; press < TabsUntilFocused; press++)
        {
            await this.PressAsync("Tab");
            if (await control.EvaluateAsync<bool>(OutlinePageScripts.HoldsFocus))
            {
                return;
            }
        }

        throw new InvalidOperationException($"Tab did not reach the control '{Texts.In(this.language, textKey)}' in {TabsUntilFocused} presses.");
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

            var wanted = OutlineText.DepthOf(lines[index]);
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

    public async Task TypeAsync(string text)
    {
        await this.page.Keyboard.TypeAsync(text);
        await this.WaitForNextFrameAsync();
    }

    public async Task PressAsync(string key)
    {
        await this.page.Keyboard.PressAsync(key);
        await this.WaitForNextFrameAsync();
    }

    public async Task ShouldShowAsync(string expected) =>
        (await this.LookUntilAsync(this.ShownOutlineAsync, expected)).ShouldBe(expected);

    public async Task ShouldShowLastAsync(string title)
    {
        var lastLine = OutlineText.Of([new OutlineTextLine(0, title, false)]);
        var shown = await this.LookUntilAsync(async () => (await this.ShownOutlineAsync()).Split('\n')[^1], lastLine);
        shown.ShouldBe(lastLine);
    }

    public async Task ShouldTintTheEditedLineWithTheAccentCaretAsync()
    {
        var line = await this.page.EvaluateAsync<EditedLine>(OutlinePageScripts.EditedLine, OutlineIds);
        line.LineBackground.ShouldNotBe(line.OutlineBackground);
        line.FieldBackground.ShouldBe(TransparentColour);
        line.FieldBorder.ShouldBe(NoStyle);
        line.FieldOutline.ShouldBe(NoStyle);
        line.Caret.ShouldBe(line.Accent);
    }

    public async Task ShouldShowTitleOnLinesAsync(string title, int lines) =>
        (await this.LookUntilAsync(() => this.page.EvaluateAsync<int?>(OutlinePageScripts.LinesOfTitle, new { ids = OutlineIds, title }), lines)).ShouldBe(lines);

    public async Task ShouldShowNoTitleWithLineBreakAsync() =>
        (await this.page.EvaluateAsync<string[]>(OutlinePageScripts.TitlesWithLineBreak, OutlineIds)).ShouldBeEmpty();

    public async Task ShouldShowEveryTitleInFullAsync() =>
        (await this.page.EvaluateAsync<string[]>(OutlinePageScripts.ClippedTitles, OutlineIds)).ShouldBeEmpty();

    public async Task ShouldShowUnderAsync(string parent, string child)
    {
        var titles = await this.page.EvaluateAsync<string[]?>(OutlinePageScripts.TitlesDirectlyUnder, new { ids = OutlineIds, title = parent });
        titles.ShouldNotBeNull(NoItemWithTitle(parent));
        titles.ShouldContain(child);
    }

    public async Task ShouldMarkOnlyAsSelectedAsync(string title)
    {
        var onlyThisLine = new SelectionMarks(title, title);
        (await this.LookUntilAsync(this.SelectionMarksAsync, onlyThisLine)).ShouldBe(onlyThisLine);
    }

    public async Task ShouldMarkSelectedLineOnlyByItsTintAsync(string title)
    {
        var marks = await this.page.EvaluateAsync<string[]?>(OutlinePageScripts.MarksOfLine, new { ids = OutlineIds, title });
        marks.ShouldNotBeNull(NoItemWithTitle(title));
        marks.ShouldAllBe(mark => mark == NoStyle);
        await this.ShouldMarkOnlyAsSelectedAsync(title);
    }

    public async Task ShouldNameTheTreeAsync(string name) =>
        await Assertions.Expect(this.page.GetByTestId(TestIds.TreeName)).ToHaveTextAsync(name);

    public async Task ShouldTintLineAcrossTheOutlineAsync(string title)
    {
        var line = await this.page.EvaluateAsync<LineBox?>(OutlinePageScripts.LineOfTitle, new { ids = OutlineIds, title });
        line.ShouldNotBeNull(NoItemWithTitle(title));
        line.Start.ShouldBe(0, SubPixel);
        line.Width.ShouldBe(line.OutlineWidth, SubPixel);
        line.Divider.ShouldBe(SolidDivider);
        line.LineBackground.ShouldNotBe(line.OutlineBackground);
    }

    public async Task ShouldShowItemAsync(string title) =>
        await Assertions.Expect(this.TitleLocator(title)).ToBeVisibleAsync();

    public async Task ShouldShowFirstItemAsync(string title) =>
        await Assertions.Expect(this.page.GetByTestId(TestIds.ItemTitle).First).ToHaveTextAsync(title);

    public async Task ShouldSelectAndFocusAsync(string title) =>
        await Assertions.Expect(this.page.GetByRole(AriaRole.Tree).GetByRole(AriaRole.Treeitem, new() { Name = title, Exact = true, Selected = true })).ToBeFocusedAsync();

    public async Task ShouldFocusLineAsync(string title) =>
        await Assertions.Expect(this.page.GetByRole(AriaRole.Tree).GetByRole(AriaRole.Treeitem, new() { Name = title, Exact = true })).ToBeFocusedAsync();

    public async Task ShouldFocusControlAsync(string textKey) => await Assertions.Expect(this.Control(textKey)).ToBeFocusedAsync();

    public async Task ShouldFocusTitleFieldAsync(string title)
    {
        var field = this.page.GetByRole(AriaRole.Textbox, new() { Name = Texts.In(this.language, OutlineTexts.Title), Exact = true });
        await Assertions.Expect(field).ToBeFocusedAsync();
        await Assertions.Expect(field).ToHaveValueAsync(title);
    }

    public async Task ShouldOfferAsync(string textKey) => await Assertions.Expect(this.Control(textKey)).ToBeVisibleAsync();

    public async Task CloseAsync()
    {
        this.page.Console -= this.RecordConsoleError;
        this.page.PageError -= this.RecordPageError;
        this.page.Response -= this.RecordFailure;
        await this.LetGoOfTheTouchscreenAsync();
        await this.browser.GiveBackAsync(this.page, this.errors.Count == 0 ? PageCondition.Usable : PageCondition.Broken);
        this.errors.ShouldBeEmpty();
    }

    private static async Task<Phone> OpenAsync(BrowserFixture browser, string device, string locale, ColorScheme colorScheme, PageSettings settings, string? tree = null) =>
        await OpenOnAsync(browser, await browser.LendPageAsync(SetupOf(device, locale, colorScheme, settings)), locale, tree);

    private static async Task<Phone> OpenOnAsync(BrowserFixture browser, LentPage lent, string locale, string? tree)
    {
        var phone = new Phone(browser, lent.Page, CultureInfo.GetCultureInfo(locale));
        switch (lent.Start)
        {
            case PageStart.Blank:
                await phone.page.AddInitScriptAsync(OutlinePageScripts.LoadedStateOf(tree));
                await phone.page.GotoAsync(browser.Address.ToString());
                await phone.WaitUntilStartedAsync();
                break;
            case PageStart.Used:
                await phone.StartAgainWithAsync(tree);
                break;
        }

        return phone;
    }

    private static PageSetup SetupOf(string device, string locale, ColorScheme colorScheme, PageSettings settings) =>
        new(device, locale, colorScheme, OutlinePageScripts.SetupOf(SubPixel, settings));

    private async Task WaitUntilStartedAsync()
    {
        await this.page.GetByTestId(TestIds.Outline).WaitForAsync();
        await this.page.EvaluateAsync(OutlinePageScripts.FontsLoaded);
        await this.WaitForNextFrameAsync();
    }

    private async Task SaveScreenshotAsync(string state, Look look, ScreenshotAnimations animations) =>
        await this.page.ScreenshotAsync(new()
        {
            Path = Screenshots.PathOf(state, look),
            Animations = animations,
            Caret = ScreenshotCaret.Hide,
        });

    private ILocator TitleLocator(string title) =>
        this.page.GetByTestId(TestIds.ItemTitle).Filter(new() { HasTextRegex = new Regex($"^{Regex.Escape(title)}$") });

    private async Task<SelectionMarks> SelectionMarksAsync()
    {
        var marked = await this.page.EvaluateAsync<MarkedLines>(OutlinePageScripts.MarkedAsSelected, OutlineIds);
        return new SelectionMarks(string.Join(TitleSeparator, marked.Selected), string.Join(TitleSeparator, marked.Tinted));
    }

    private async Task<T> LookUntilAsync<T>(Func<Task<T>> look, T wanted)
    {
        var start = TimeProvider.System.GetTimestamp();
        var seen = await look();
        while (!EqualityComparer<T>.Default.Equals(seen, wanted) && TimeProvider.System.GetElapsedTime(start) < LookingTime)
        {
            await this.WaitForNextFrameAsync();
            seen = await look();
        }

        return seen;
    }

    private ILocator Control(string textKey) =>
        this.page.GetByRole(AriaRole.Button, new() { Name = Texts.In(this.language, textKey), Exact = true });

    private async Task<string> ShownOutlineAsync()
    {
        var lines = await this.page.EvaluateAsync<ShownLine[]>(OutlinePageScripts.ShownLines, OutlineIds);
        return OutlineText.Of(lines.Select(line => new OutlineTextLine(line.Depth, line.Title, line.IsEdited)));
    }

    private static string NoItemWithTitle(string title) => $"No item has the title '{title}'.";

    private static bool IsFromToolsOfDebugBuilds(string url) => url.Contains(ToolsOfDebugBuilds, StringComparison.Ordinal);

    private void RecordPageError(object? sender, string error) => this.errors.Add(error);

    private void RecordFailure(object? sender, IResponse response)
    {
        if (!response.Ok && response.Status != (int)HttpStatusCode.NotModified && !IsFromToolsOfDebugBuilds(response.Url))
        {
            this.errors.Add($"{response.Status} {response.Url}");
        }
    }

    private void RecordConsoleError(object? sender, IConsoleMessage message)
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

    private sealed record EditedLine
    {
        public string LineBackground { get; init; } = "";

        public string OutlineBackground { get; init; } = "";

        public string FieldBackground { get; init; } = "";

        public string FieldBorder { get; init; } = "";

        public string FieldOutline { get; init; } = "";

        public string Caret { get; init; } = "";

        public string Accent { get; init; } = "";
    }

    private sealed record SelectionMarks(string Selected, string Tinted);

    private sealed record MarkedLines
    {
        public string[] Selected { get; init; } = [];

        public string[] Tinted { get; init; } = [];
    }
}
