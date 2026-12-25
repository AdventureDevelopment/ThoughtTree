namespace ThoughtTree.Client.Specs.Support;

public sealed class EveryLook
{
    private readonly IReadOnlyList<(Look Look, Phone Phone)> screens;

    private EveryLook(IReadOnlyList<(Look Look, Phone Phone)> screens) => this.screens = screens;

    public static async Task<EveryLook> OpenAsync(BrowserFixture browser) => await OpenAsync(browser, Look.ForPullRequests);

    public static async Task<EveryLook> OpenAsync(BrowserFixture browser, PageSettings settings) =>
        await OpenEachAsync(Look.ForPullRequests, look => Phone.OpenAsync(browser, look, settings));

    public static async Task<EveryLook> OpenAsync(BrowserFixture browser, IReadOnlyList<Look> looks) =>
        await OpenEachAsync(looks, look => Phone.OpenAsync(browser, look));

    public static async Task<EveryLook> OpenInAPreviewAsync(BrowserFixture browser) =>
        await OpenEachAsync(Look.ForPullRequests, look => Phone.OpenInAPreviewAsync(browser, look));

    private static async Task<EveryLook> OpenEachAsync(IReadOnlyList<Look> looks, Func<Look, Task<Phone>> open)
    {
        var screens = new List<(Look Look, Phone Phone)>();
        foreach (var look in looks)
        {
            screens.Add((look, await open(look)));
        }

        return new EveryLook(screens);
    }

    public async Task DoAsync(Func<Phone, Task> step)
    {
        foreach (var (_, phone) in this.screens)
        {
            await step(phone);
        }
    }

    public async Task SaveScreenshotsAsync(string state)
    {
        foreach (var (look, phone) in this.screens)
        {
            await phone.SaveScreenshotAsync(state, look);
        }
    }

    public async Task SaveScreenshotsWithRunningAnimationsAsync(string state)
    {
        foreach (var (look, phone) in this.screens)
        {
            await phone.SaveScreenshotWithRunningAnimationsAsync(state, look);
        }
    }

    public async Task CloseAsync() => await this.DoAsync(phone => phone.CloseAsync());
}
