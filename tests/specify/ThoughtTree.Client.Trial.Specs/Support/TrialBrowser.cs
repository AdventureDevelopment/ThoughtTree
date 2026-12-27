using Microsoft.Playwright;
using ThoughtTree.Client.Specs.Support;

namespace ThoughtTree.Client.Trial.Specs.Support;

public sealed class TrialBrowser : IAsyncLifetime
{
    private Site? site;

    private Site Running => this.site ?? throw new InvalidOperationException("The browser is not started yet.");

    public async Task InitializeAsync()
    {
        var playwright = await Playwright.CreateAsync();
        this.site = new Site(await StaticSiteHost.StartAsync(), playwright, await playwright.Chromium.LaunchAsync());
    }

    public async Task<TrialPhone> OpenAsync(BrowserNewContextOptions? options = null, string fragment = "")
    {
        var context = await this.Running.Browser.NewContextAsync(options ?? this.Phone());
        return await TrialPhone.OpenAsync(await context.NewPageAsync(), new Uri(this.Running.Host.Address, fragment));
    }

    public BrowserNewContextOptions Phone() => this.Device("Pixel 7", ColorScheme.Light);

    public BrowserNewContextOptions Device(string name, ColorScheme colours) => new(this.Running.Playwright.Devices[name]) { Locale = "en", ColorScheme = colours };

    public async Task DisposeAsync()
    {
        await this.Running.Browser.DisposeAsync();
        this.Running.Playwright.Dispose();
        await this.Running.Host.DisposeAsync();
    }

    private sealed record Site(StaticSiteHost Host, IPlaywright Playwright, IBrowser Browser);
}

[CollectionDefinition(Name)]
public sealed class SharedTrialBrowser : ICollectionFixture<TrialBrowser>
{
    public const string Name = "Trial browser";
}
