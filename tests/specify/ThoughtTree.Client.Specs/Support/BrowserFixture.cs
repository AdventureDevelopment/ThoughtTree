using Microsoft.Playwright;

namespace ThoughtTree.Client.Specs.Support;

public sealed class BrowserFixture : IAsyncLifetime
{
    private StaticSiteHost? host;
    private IPlaywright? playwright;
    private IBrowser? browser;

    public async Task InitializeAsync()
    {
        this.host = await StaticSiteHost.StartAsync();
        this.playwright = await Playwright.CreateAsync();
        this.browser = await this.playwright.Chromium.LaunchAsync();
    }

    public Uri Address => this.host!.Address;

    public async Task<IBrowserContext> NewContextAsync(string device, string locale) =>
        await this.NewContextAsync(device, locale, ColorScheme.Light);

    public async Task<IBrowserContext> NewContextAsync(string device, string locale, ColorScheme colorScheme)
    {
        var options = new BrowserNewContextOptions(this.playwright!.Devices[device]) { Locale = locale, ColorScheme = colorScheme };
        return await this.browser!.NewContextAsync(options);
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
}

[CollectionDefinition(Name)]
public sealed class SharedBrowser : ICollectionFixture<BrowserFixture>
{
    public const string Name = "Browser";
}
