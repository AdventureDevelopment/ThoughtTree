using Microsoft.Playwright;

namespace ThoughtTree.Client.Specs.Support;

public sealed class BrowserFixture : IAsyncLifetime
{
    private readonly List<SharedPage> sharedPages = [];
    private StaticSiteHost? host;
    private IPlaywright? playwright;
    private IBrowser? browser;

    public Uri Address => this.host!.Address;

    public PageReuse Reuse { get; } = PageReuses.FromEnvironment();

    public async Task InitializeAsync()
    {
        this.host = await StaticSiteHost.StartAsync();
        this.playwright = await Playwright.CreateAsync();
        this.browser = await this.playwright.Chromium.LaunchAsync();
    }

    public async Task<LentPage> LendPageAsync(PageSetup setup) =>
        this.Reuse == PageReuse.Shared ? await this.LendSharedPageAsync(setup) : await this.LendFreshPageAsync(setup);

    public async Task<LentPage> LendFreshPageAsync(PageSetup setup) => new(await this.NewPageAsync(setup), PageStart.Blank);

    public async Task GiveBackAsync(IPage page, PageCondition condition)
    {
        var shared = this.sharedPages.Find(candidate => candidate.Page == page);
        switch (condition)
        {
            case PageCondition.Usable when shared is not null:
                await page.Context.ClearPermissionsAsync();
                await page.EmulateMediaAsync(new() { Media = Media.Null, ReducedMotion = ReducedMotion.Null });
                var deviceViewport = this.DeviceOptions(shared.Setup.Device).ViewportSize!;
                await page.SetViewportSizeAsync(deviceViewport.Width, deviceViewport.Height);
                shared.Lent = false;
                break;
            case PageCondition.Usable:
            case PageCondition.Broken:
            case PageCondition.Altered:
                if (shared is not null)
                {
                    this.sharedPages.Remove(shared);
                }

                await page.Context.CloseAsync();
                break;
        }
    }

    public async Task DisposeAsync()
    {
        if (this.browser is not null)
        {
            await this.browser.DisposeAsync();
        }

        this.playwright?.Dispose();
        if (this.host is not null)
        {
            await this.host.DisposeAsync();
        }
    }

    private async Task<LentPage> LendSharedPageAsync(PageSetup setup)
    {
        if (this.sharedPages.Find(candidate => !candidate.Lent && candidate.Setup == setup && !candidate.Page.IsClosed) is { } free)
        {
            free.Lent = true;
            return new LentPage(free.Page, PageStart.Used);
        }

        var page = await this.NewPageAsync(setup);
        this.sharedPages.Add(new SharedPage(setup, page) { Lent = true });
        return new LentPage(page, PageStart.Blank);
    }

    public const string DesktopBrowserSuffix = ", desktop browser";

    private const string DesktopBrowser = "Desktop Chrome";

    private static void KeepListeningForFileChoosers(object? page, IFileChooser chooser)
    {
    }

    private async Task<IPage> NewPageAsync(PageSetup setup)
    {
        var options = new BrowserNewContextOptions(this.DeviceOptions(setup.Device)) { Locale = setup.Locale, ColorScheme = setup.ColorScheme };
        var context = await this.browser!.NewContextAsync(options);
        await context.AddInitScriptAsync(setup.InitScript);
        var page = await context.NewPageAsync();
        page.FileChooser += KeepListeningForFileChoosers;
        return page;
    }

    private BrowserNewContextOptions DeviceOptions(string device)
    {
        if (!device.EndsWith(DesktopBrowserSuffix, StringComparison.Ordinal))
        {
            return this.playwright!.Devices[device];
        }

        var options = this.playwright!.Devices[device[..^DesktopBrowserSuffix.Length]];
        options.UserAgent = this.playwright.Devices[DesktopBrowser].UserAgent;
        return options;
    }

    private sealed record SharedPage(PageSetup Setup, IPage Page)
    {
        public bool Lent { get; set; }
    }
}

[CollectionDefinition(Name)]
public sealed class SharedBrowser : ICollectionFixture<BrowserFixture>
{
    public const string Name = "Browser";
}
