using Microsoft.Playwright;

namespace ThoughtTree.Client.Specs.Support;

/// <summary>One site host and one headless Chromium per test run, shared by every UI specification (architecture.md section 8).</summary>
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

    public async Task<Phone> OpenPhoneAsync() => await this.OpenPhoneAsync("en-US");

    /// <summary>Opens the app on a phone whose device language is the given locale, for example "de-DE".</summary>
    public async Task<Phone> OpenPhoneAsync(string locale)
    {
        var options = new BrowserNewContextOptions(this.playwright!.Devices["Pixel 7"]) { Locale = locale };
        var context = await this.browser!.NewContextAsync(options);
        return await Phone.OpenAsync(context, this.host!.Address);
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

/// <summary>Lets every UI specification class share the one <see cref="BrowserFixture"/>.</summary>
[CollectionDefinition(Name)]
public sealed class SharedBrowser : ICollectionFixture<BrowserFixture>
{
    public const string Name = "Browser";
}
