namespace ThoughtTree.Client.Specs.Support;

public sealed class EveryLook
{
    private readonly IReadOnlyList<(Look Look, Phone Phone)> screens;

    private EveryLook(IReadOnlyList<(Look Look, Phone Phone)> screens) => this.screens = screens;

    public static async Task<EveryLook> OpenAsync(BrowserFixture browser) => await OpenAsync(browser, Look.ForPullRequests);

    public static async Task<EveryLook> OpenAsync(BrowserFixture browser, IReadOnlyList<Look> looks)
    {
        var screens = new List<(Look Look, Phone Phone)>();
        foreach (var look in looks)
        {
            screens.Add((look, await Phone.OpenAsync(browser, look)));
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

    public async Task CloseAsync() => await this.DoAsync(phone => phone.CloseAsync());
}
