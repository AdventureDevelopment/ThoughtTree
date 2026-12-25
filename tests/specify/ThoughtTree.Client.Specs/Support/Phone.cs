using System.Globalization;
using Microsoft.Playwright;
using ThoughtTree.Client.Outline;
using ThoughtTree.Testing.Outline;

namespace ThoughtTree.Client.Specs.Support;

public sealed class Phone
{
    private const int TabsUntilFocused = 20;

    private const string BlankPage = "about:blank";

    private const string SelectOneBack = "Shift+ArrowLeft";

    private const int OnScreenKeyboardHeight = 320;

    private const int WideTabletWidth = 2000;

    private const int WideTabletHeight = 1200;

    private const int PageClockStep = 10;

    private const int WheelStep = 200;

    private static readonly TimeSpan PastTheKeyboardSettleTime = TimeSpan.FromMilliseconds(400);

    private static readonly string[] ClipboardPermissions = ["clipboard-read", "clipboard-write"];

    private readonly BrowserFixture browser;
    internal PageCore Core { get; }
    private readonly IPage page;
    private readonly PageErrors errors;
    private bool keyboardOpen;

    private Phone(BrowserFixture browser, IPage page, CultureInfo language)
    {
        this.browser = browser;
        this.page = page;
        this.Core = new PageCore(page, language);
        this.Bars = new PhoneBars(this.Core);
        this.Capture = new PhoneCapture(this.Core);
        this.Drag = new PhoneDrag(this.Core);
        this.Note = new PhoneNote(this.Core);
        this.Focus = new PhoneFocus(this.Core, this.Note);
        this.Styles = new PhoneStyles(this.Core);
        this.Fonts = new PhoneFonts(this.Core);
        this.Marks = new PhoneMarks(this.Core);
        this.Messages = new PhoneMessages(this.Core);
        this.More = new PhoneMore(this.Core);
        this.Rows = new PhoneRows(this.Core);
        this.errors = new PageErrors(page);
    }

    public PhoneBars Bars { get; }

    public PhoneCapture Capture { get; }

    public PhoneDrag Drag { get; }

    public PhoneFocus Focus { get; }

    public PhoneFonts Fonts { get; }

    public PhoneNote Note { get; }

    public PhoneStyles Styles { get; }

    public PhoneMarks Marks { get; }

    public PhoneMessages Messages { get; }

    public PhoneMore More { get; }

    public PhoneRows Rows { get; }

    public static async Task<Phone> OpenAsync(BrowserFixture browser, string locale = Locales.English) =>
        await OpenAsync(browser, Devices.WidePhone, locale, ColorScheme.Light, PageSettings.Default);

    public static async Task<Phone> OpenAsync(BrowserFixture browser, Look look) => await OpenAsync(browser, look, PageSettings.Default);

    public static async Task<Phone> OpenAsync(BrowserFixture browser, Look look, PageSettings settings) =>
        await OpenAsync(browser, look.Device, look.Locale, look.ColorScheme, settings);

    public static async Task<Phone> OpenNarrowAsync(BrowserFixture browser, string locale = Locales.English) =>
        await OpenOnAsync(browser, Devices.NarrowPhone, locale);

    public static async Task<Phone> OpenInLandscapeAsync(BrowserFixture browser, string locale = Locales.English) =>
        await OpenOnAsync(browser, Devices.NarrowPhoneInLandscape, locale);

    public static async Task<Phone> OpenTabletAsync(BrowserFixture browser, string locale = Locales.English) =>
        await OpenOnAsync(browser, Devices.TabletInLandscape, locale);

    public static async Task<Phone> OpenWideTabletAsync(BrowserFixture browser)
    {
        var tablet = await OpenTabletAsync(browser);
        await tablet.page.SetViewportSizeAsync(WideTabletWidth, WideTabletHeight);
        await tablet.Core.WaitForNextFrameAsync();
        return tablet;
    }

    public static async Task<Phone> OpenTabletWithAHardwareKeyboardAsync(BrowserFixture browser) =>
        await OpenOnAsync(browser, Devices.TabletWithAHardwareKeyboard, Locales.English);

    public static async Task<Phone> OpenOnAsync(BrowserFixture browser, string device, string locale) =>
        await OpenOnAsync(browser, device, locale, PageSettings.Default);

    public static async Task<Phone> OpenOnAsync(BrowserFixture browser, string device, string locale, PageSettings settings) =>
        await OpenAsync(browser, device, locale, ColorScheme.Light, settings);

    public static async Task<Phone> OpenWithTreeAsync(BrowserFixture browser, string tree) =>
        await OpenAsync(browser, Devices.WidePhone, Locales.English, ColorScheme.Light, PageSettings.Default, tree);

    public static async Task<Phone> OpenInAPreviewAsync(BrowserFixture browser, string? tree = null) => await StartedInAPreviewAsync(await OpenAsync(browser), tree);

    public static async Task<Phone> OpenInAPreviewAsync(BrowserFixture browser, Look look) => await StartedInAPreviewAsync(await OpenAsync(browser, look));

    public static async Task<Phone> OpenWithNoHistoryAsync(BrowserFixture browser) =>
        await OpenOnAsync(browser, await browser.LendFreshPageAsync(SetupOf(Devices.WidePhone, Locales.English, ColorScheme.Light, PageSettings.Default)), Locales.English, null);

    public async Task SaveScreenshotAsync(string state, Look look) => await this.SaveScreenshotAsync(state, look, ScreenshotAnimations.Disabled);

    public async Task SaveScreenshotWithRunningAnimationsAsync(string state, Look look) => await this.SaveScreenshotAsync(state, look, ScreenshotAnimations.Allow);

    public async Task TapAsync(string title) => await this.Core.TapTitleAsync(title);

    public async Task EditAsync(string title)
    {
        await this.TapAsync(title);
        await this.TapAsync(title);
    }

    public async Task WaitUntilSelectedAsync(string title) => await this.Core.ShouldSelectAndFocusAsync(title);

    public async Task WaitUntilShownAsync(string outline) => await this.ShouldShowAsync(outline);

    public async Task TapTheTreeNameAsync() => await this.Core.TapThenWaitForNextFrameAsync(this.page.GetByTestId(TestIds.TreeName));

    public async Task TapControlAsync(string textKey) => await this.Core.TapThenWaitForNextFrameAsync(this.Core.Control(textKey));

    public async Task TabToControlAsync(string textKey)
    {
        var control = this.Core.Control(textKey);
        for (var press = 0; press < TabsUntilFocused; press++)
        {
            await this.PressAsync("Tab");
            if (await control.EvaluateAsync<bool>(OutlinePageScripts.HoldsFocus))
            {
                return;
            }
        }

        throw new InvalidOperationException($"Tab did not reach the control '{Texts.In(this.Core.Language, textKey)}' in {TabsUntilFocused} presses.");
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
        await this.Core.WaitForNextFrameAsync();
    }

    public async Task PressAsync(string key) => await this.Core.PressAsync(key);

    public async Task HoldAsync(string key, int repeats)
    {
        for (var press = 0; press <= repeats; press++)
        {
            await this.page.Keyboard.DownAsync(key);
        }

        await this.page.Keyboard.UpAsync(key);
        await this.Core.WaitForNextFrameAsync();
    }

    public async Task SelectBackAsync(int characters)
    {
        for (var step = 0; step < characters; step++)
        {
            await this.Core.PressAsync(SelectOneBack);
        }
    }

    public async Task OpenTheOnScreenKeyboardAsync()
    {
        await this.SlideTheOnScreenKeyboardInAsync();
        await this.Core.LookUntilAsync(async () => await this.page.EvaluateAsync<bool>(OutlinePageScripts.OnScreenKeyboardPlaced, new { screen = TestIds.Screen, attribute = PageCore.Keyboard, onScreen = PageCore.OnScreenKeyboard }), true);
    }

    public async Task WaitUntilNoHardwareKeyboardIsAssumedAsync()
    {
        await this.page.EvaluateAsync(OutlinePageScripts.PastTheKeyboardSettleTime, new { milliseconds = PastTheKeyboardSettleTime.TotalMilliseconds });
        await this.Core.WaitForNextFrameAsync();
        await Assertions.Expect(this.page.GetByTestId(TestIds.Screen)).Not.ToHaveAttributeAsync(PageCore.Keyboard, PageCore.HardwareKeyboard);
    }

    public async Task TapIntoTheNoteAndPressPastTheKeyboardSettleTimeAsync(string title)
    {
        await this.Core.WhileThePageClockStandsAsync(PastTheKeyboardSettleTime, async () =>
        {
            await this.page.GetByTestId(TestIds.NoteReader).TapAsync();
            await this.LetThePageClockRunUntilAsync(this.page.GetByTestId(TestIds.NoteToolbar));
            var box = await PageCore.BoxOfAsync(this.Core.TitleLocator(title));
            await this.page.Mouse.MoveAsync(box.X + 1, box.Y + (box.Height / 2));
            await this.page.Mouse.DownAsync();
        });
        await this.Core.WaitForNextFrameAsync();
        await this.page.Mouse.UpAsync();
        await this.Core.WaitForNextFrameAsync();
    }

    private async Task LetThePageClockRunUntilAsync(ILocator shown)
    {
        for (var elapsed = 0; elapsed < PastTheKeyboardSettleTime.TotalMilliseconds && await shown.CountAsync() == 0; elapsed += PageClockStep)
        {
            await this.page.Clock.RunForAsync(PageClockStep);
        }
    }

    public async Task TapIntoTheNoteAndOpenTheOnScreenKeyboardAsync()
    {
        await this.Note.TapTheReadNoteAtItsStartAsync();
        await this.Note.WaitForTheToolbarAsync();
        await this.OpenTheOnScreenKeyboardAsync();
    }

    private async Task SlideTheOnScreenKeyboardInAsync()
    {
        var viewport = this.page.ViewportSize!;
        await this.page.SetViewportSizeAsync(viewport.Width, viewport.Height - OnScreenKeyboardHeight);
        this.keyboardOpen = true;
    }

    public async Task SwitchToAnotherAppAsync()
    {
        await this.page.EvaluateAsync(OutlinePageScripts.ShowPageAs, new { hidden = true });
        if (this.keyboardOpen)
        {
            var viewport = this.page.ViewportSize!;
            await this.page.SetViewportSizeAsync(viewport.Width, viewport.Height + OnScreenKeyboardHeight);
            this.keyboardOpen = false;
        }

        await this.Core.WaitForNextFrameAsync();
    }

    public async Task SwitchBackToTheAppAsync()
    {
        await this.Core.WhileThePageClockStandsAsync(PastTheKeyboardSettleTime, async () => await this.page.EvaluateAsync(OutlinePageScripts.ShowPageAs, new { hidden = false }));
        await this.Core.WaitForNextFrameAsync();
    }

    public async Task ShouldShowAsync(string expected) =>
        (await this.Core.LookUntilAsync(this.ShownOutlineAsync, expected)).ShouldBe(expected);

    public async Task ShouldShowLastAsync(string title)
    {
        var lastLine = OutlineText.Of([new OutlineTextLine(0, title, false)]);
        var shown = await this.Core.LookUntilAsync(async () => (await this.ShownOutlineAsync()).Split('\n')[^1], lastLine);
        shown.ShouldBe(lastLine);
    }

    public async Task ShouldShowUnderAsync(string parent, string child)
    {
        var titles = await this.page.EvaluateAsync<string[]?>(OutlinePageScripts.TitlesDirectlyUnder, new { ids = PageCore.OutlineIds, title = parent });
        titles.ShouldNotBeNull(PageCore.NoItemWithTitle(parent));
        titles.ShouldContain(child);
    }

    public async Task ShouldMarkOnlyAsSelectedAsync(string title)
    {
        var onlyThisLine = new PageCore.SelectionMarks(title, title);
        (await this.Core.LookUntilAsync(this.Core.SelectionMarksAsync, onlyThisLine)).ShouldBe(onlyThisLine);
    }

    public async Task ShouldMarkSelectedLineOnlyByItsTintAsync(string title)
    {
        var marks = await this.page.EvaluateAsync<string[]?>(OutlinePageScripts.MarksOfLine, new { ids = PageCore.OutlineIds, title });
        marks.ShouldNotBeNull(PageCore.NoItemWithTitle(title));
        marks.ShouldAllBe(mark => mark == PageCore.NoStyle);
        await this.ShouldMarkOnlyAsSelectedAsync(title);
    }

    public async Task ShouldNameTheTreeAsync(string name) =>
        await Assertions.Expect(this.page.GetByTestId(TestIds.TreeName)).ToHaveTextAsync(name);

    public async Task ShouldShowItemAsync(string title) =>
        await Assertions.Expect(this.Core.TitleLocator(title)).ToBeVisibleAsync();

    public async Task ShouldShowFirstItemAsync(string title) =>
        await Assertions.Expect(this.page.GetByTestId(TestIds.ItemTitle).First).ToHaveTextAsync(title);

    public async Task SelectAsync(string title) => await this.Core.SelectAsync(title);

    public async Task ShouldSelectAndFocusAsync(string title) => await this.Core.ShouldSelectAndFocusAsync(title);

    public async Task ShouldFocusLineAsync(string title) =>
        await Assertions.Expect(this.page.GetByRole(AriaRole.Tree).GetByRole(AriaRole.Treeitem, new() { Name = title, Exact = true })).ToBeFocusedAsync();

    public async Task ShouldFocusControlAsync(string textKey) => await Assertions.Expect(this.Core.Control(textKey)).ToBeFocusedAsync();

    public async Task ShouldFocusTitleFieldAsync(string title)
    {
        var field = this.page.GetByRole(AriaRole.Textbox, new() { Name = Texts.In(this.Core.Language, OutlineTexts.Title), Exact = true });
        await Assertions.Expect(field).ToBeFocusedAsync();
        await Assertions.Expect(field).ToHaveValueAsync(title);
    }

    public async Task ShouldOfferAsync(string textKey) => await Assertions.Expect(this.Core.Control(textKey)).ToBeVisibleAsync();

    public async Task GoBackInTheBrowserAsync() => await this.page.GoBackAsync();

    public async Task GoForwardInTheBrowserAsync() => await this.page.GoForwardAsync();

    public async Task ReloadAsync()
    {
        await this.page.ReloadAsync();
        await this.page.GetByTestId(TestIds.Outline).WaitForAsync();
    }

    public async Task PasteAsync(string text)
    {
        await this.page.Context.GrantPermissionsAsync(ClipboardPermissions);
        await this.page.EvaluateAsync(OutlinePageScripts.WriteClipboard, text);
        await this.PressAsync("ControlOrMeta+V");
    }

    public async Task TurnTheWheelDownAsync()
    {
        await this.page.GetByTestId(TestIds.Outline).HoverAsync();
        await this.page.Mouse.WheelAsync(0, WheelStep);
        await this.Core.WaitForNextFrameAsync();
    }

    public async Task LetScrollingEndAsync() => await this.page.EvaluateAsync(OutlinePageScripts.LetScrollingEnd);

    public async Task ScrollTheOutlineToTheEndAsync() =>
        await this.page.GetByTestId(TestIds.Outline).EvaluateAsync(OutlinePageScripts.ScrollToTheEnd);

    public async Task<double> OutlineScrollOffsetAsync() => await this.Core.OutlineScrollOffsetAsync();

    public async Task ShouldShowNoAppAsync() => await Assertions.Expect(this.page).ToHaveURLAsync(BlankPage);

    public async Task ShouldShowTheOutlineAsync() => await Assertions.Expect(this.page.GetByTestId(TestIds.Outline)).ToBeVisibleAsync();

    public async Task LoadAsync(string tree) => await this.StartAgainWithAsync(tree);

    public async Task ResetAsync() => await this.StartAgainWithAsync(null);

    public async Task AdvanceTimeAsync(TimeSpan time) =>
        await this.page.EvaluateAsync(OutlinePageScripts.AdvanceTime, time.TotalSeconds);

    public async Task ShouldKeepTimeAsync(DateTimeOffset expected) =>
        DateTimeOffset.Parse(await this.page.EvaluateAsync<string>(OutlinePageScripts.TimeNow), CultureInfo.InvariantCulture).ShouldBe(expected);

    public async Task CloseAsync()
    {
        this.errors.StopRecording();
        await this.Drag.LetGoOfTheTouchscreenAsync();
        await this.browser.GiveBackAsync(this.page, this.Core.HasReplacedThePageClock || this.Core.HasARefusingBrowser ? PageCondition.Altered : this.errors.Condition);
        this.errors.ShouldBeNone();
    }

    private static async Task<Phone> StartedInAPreviewAsync(Phone phone, string? tree = null)
    {
        await phone.StartAgainWithAsync(tree, isAPreview: true);
        return phone;
    }

    private async Task StartAgainWithAsync(string? tree, bool isAPreview = false)
    {
        await this.page.EvaluateAsync(OutlinePageScripts.StartAgainWith, new { tree, isAPreview });
        await this.WaitUntilStartedAsync();
    }

    private async Task WaitUntilStartedAsync()
    {
        await this.page.GetByTestId(TestIds.Outline).WaitForAsync();
        await this.page.EvaluateAsync(OutlinePageScripts.FontsLoaded);
        await this.Core.WaitForNextFrameAsync();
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
        new(device, locale, colorScheme, OutlinePageScripts.SetupOf(PageCore.SubPixel, settings));

    private async Task SaveScreenshotAsync(string state, Look look, ScreenshotAnimations animations) =>
        await this.page.ScreenshotAsync(new()
        {
            Path = Screenshots.PathOf(state, look),
            Animations = animations,
            Caret = ScreenshotCaret.Hide,
        });

    private async Task<string> ShownOutlineAsync()
    {
        var lines = await this.page.EvaluateAsync<ShownLine[]>(OutlinePageScripts.ShownLines, PageCore.OutlineIds);
        return OutlineText.Of(lines.Select(line => new OutlineTextLine(line.Depth, line.Title, line.IsEdited)));
    }

    private sealed record ShownLine
    {
        public int Depth { get; init; }

        public string Title { get; init; } = "";

        public bool IsEdited { get; init; }
    }
}
