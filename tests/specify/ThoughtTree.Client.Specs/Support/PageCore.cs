using System.Globalization;
using System.Text.RegularExpressions;
using Microsoft.Playwright;
using ThoughtTree.Client.Outline;

namespace ThoughtTree.Client.Specs.Support;

public sealed class PageCore
{
    public const double SubPixel = 0.5;

    public const double WholePixel = 1;

    public const string NoStyle = "none";

    public const string TransparentColour = "rgba(0, 0, 0, 0)";

    public const string AriaExpanded = "aria-expanded";

    public const string AriaHidden = "aria-hidden";

    public const string Keyboard = "data-keyboard";

    public const string HardwareKeyboard = "hardware";

    public const string OnScreenKeyboard = "on-screen";

    private const string TitleSeparator = ", ";

    private const int PauseAttempts = 5;

    private static readonly TimeSpan LookingTime = TimeSpan.FromSeconds(5);

    internal PageCore(IPage page, CultureInfo language)
    {
        this.Page = page;
        this.Language = language;
    }

    internal bool HasReplacedThePageClock { get; private set; }

    internal bool HasARefusingBrowser { get; private set; }

    public static object OutlineIds { get; } = new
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

    public IPage Page { get; }

    public CultureInfo Language { get; }

    public static string NoItemWithTitle(string title) => $"No item has the title '{title}'.";

    public static async Task ShouldOpenInANewTabAsync(ILocator link)
    {
        await Assertions.Expect(link).ToHaveAttributeAsync("target", "_blank");
        await Assertions.Expect(link).ToHaveAttributeAsync("rel", "noopener noreferrer");
    }

    public static async Task<LocatorBoundingBoxResult> BoxOfAsync(ILocator element)
    {
        var box = await element.BoundingBoxAsync();
        box.ShouldNotBeNull("The element is not shown.");
        return box;
    }

    public async Task LetTheBrowserRefuseAsync(string refusal)
    {
        this.HasARefusingBrowser = true;
        await this.Page.EvaluateAsync(refusal);
    }

    public async Task WhileThePageClockStandsAsync(TimeSpan thenRunFor, Func<Task> gesture)
    {
        var clock = this.Page.Clock;
        if (!this.HasReplacedThePageClock)
        {
            await clock.InstallAsync();
            this.HasReplacedThePageClock = true;
        }

        await this.PauseThePageClockAsync(clock);
        try
        {
            await gesture();
            await clock.RunForAsync((long)thenRunFor.TotalMilliseconds);
        }
        finally
        {
            await clock.ResumeAsync();
        }
    }

    public async Task TapTitleAsync(string title) => await this.TapThenWaitForNextFrameAsync(this.TitleLocator(title));

    public async Task PressAsync(string key)
    {
        await this.Page.Keyboard.PressAsync(key);
        await this.WaitForNextFrameAsync();
    }

    public async Task SelectAsync(string title)
    {
        var selectedLine = this.Page.GetByRole(AriaRole.Tree).GetByRole(AriaRole.Treeitem, new() { Name = title, Exact = true, Selected = true });
        if (await selectedLine.CountAsync() == 0)
        {
            await this.TapTitleAsync(title);
        }

        await this.ShouldSelectAndFocusAsync(title);
    }

    public async Task ShouldSelectAndFocusAsync(string title) =>
        await Assertions.Expect(this.Page.GetByRole(AriaRole.Tree).GetByRole(AriaRole.Treeitem, new() { Name = title, Exact = true, Selected = true })).ToBeFocusedAsync();

    public async Task<double> OutlineScrollOffsetAsync() =>
        await this.Page.GetByTestId(TestIds.Outline).EvaluateAsync<double>(OutlinePageScripts.ScrollOffset);

    public async Task TapThenWaitForNextFrameAsync(ILocator target, LocatorTapOptions? options = null)
    {
        await target.TapAsync(options);
        await this.WaitForNextFrameAsync();
    }

    public async Task WaitForNextFrameAsync() => await this.Page.EvaluateAsync(OutlinePageScripts.AfterNextFrame);

    public async Task<T> LookUntilAsync<T>(Func<Task<T>> look, T wanted)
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

    public async Task<SelectionMarks> SelectionMarksAsync()
    {
        var marked = await this.Page.EvaluateAsync<MarkedLines>(OutlinePageScripts.MarkedAsSelected, OutlineIds);
        return new SelectionMarks(string.Join(TitleSeparator, marked.Selected), string.Join(TitleSeparator, marked.Tinted));
    }

    public ILocator TitleLocator(string title) =>
        this.Page.GetByTestId(TestIds.ItemTitle).Filter(new() { HasTextRegex = new Regex($"^{Regex.Escape(title)}$") });

    public ILocator Control(string textKey) =>
        this.Page.GetByRole(AriaRole.Button, new() { Name = Texts.In(this.Language, textKey), Exact = true });

    public ILocator Line(string title) =>
        this.Page.GetByRole(AriaRole.Tree).GetByRole(AriaRole.Treeitem, new() { Name = title, Exact = true });

    public ILocator OwnNode(string title) => this.Line(title).GetByTestId(TestIds.Node).First;

    public ILocator Mark(string title) => this.OwnNode(title).GetByTestId(TestIds.Mark);

    private async Task PauseThePageClockAsync(IClock clock)
    {
        for (var attempt = 1; ; attempt++)
        {
            var now = await this.Page.EvaluateAsync<long>(OutlinePageScripts.PageClockNow);
            try
            {
                await clock.PauseAtAsync(DateTimeOffset.FromUnixTimeMilliseconds(now + 1).UtcDateTime);
                return;
            }
            catch (PlaywrightException) when (attempt < PauseAttempts)
            {
            }
        }
    }

    public sealed record SelectionMarks(string Selected, string Tinted);

    private sealed record MarkedLines
    {
        public string[] Selected { get; init; } = [];

        public string[] Tinted { get; init; } = [];
    }
}
